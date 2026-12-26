using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Business.Services;
using TKDK.DataAccess.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.Tests
{
    public class AuditLogServiceTests
    {
        [Fact]
        public void GetAll_KayitlariGetirmeli()
        {
            // Arrange
            var kayitlar = new List<AuditLog>
            {
                new AuditLog
                {
                    Id = 1,
                    Islem = "Kullanıcı Oluşturma",
                    Aciklama = "Test kullanıcısı oluşturuldu."
                },
                new AuditLog
                {
                    Id = 2,
                    Islem = "Rol Değiştirme",
                    Aciklama = "Kullanıcının rolü değiştirildi."
                }
            };

            var mockRepository = new Mock<IAuditLogRepository>();

            mockRepository
                .Setup(x => x.GetAll())
                .Returns(kayitlar);

            var service = new AuditLogService(mockRepository.Object);

            // Act
            var sonuc = service.GetAll();

            // Assert
            Assert.NotNull(sonuc);
            Assert.Equal(2, sonuc.Count);
            Assert.Equal("Kullanıcı Oluşturma", sonuc[0].Islem);

            mockRepository.Verify(x => x.GetAll(), Times.Once);
        }

        [Fact]
        public void GetById_KayitVarsaKaydiGetirmeli()
        {
            // Arrange
            var kayit = new AuditLog
            {
                Id = 1,
                Islem = "Rol Değiştirme",
                Aciklama = "Kullanıcının rolü değiştirildi."
            };

            var mockRepository = new Mock<IAuditLogRepository>();

            mockRepository
                .Setup(x => x.GetById(1))
                .Returns(kayit);

            var service = new AuditLogService(mockRepository.Object);

            // Act
            var sonuc = service.GetById(1);

            // Assert
            Assert.NotNull(sonuc);
            Assert.Equal(1, sonuc.Id);
            Assert.Equal("Rol Değiştirme", sonuc.Islem);

            mockRepository.Verify(x => x.GetById(1), Times.Once);
        }

        [Fact]
        public void GetById_KayitYoksaNullDonmeli()
        {
            // Arrange
            var mockRepository = new Mock<IAuditLogRepository>();

            mockRepository
                .Setup(x => x.GetById(99))
                .Returns((AuditLog?)null);

            var service = new AuditLogService(mockRepository.Object);

            // Act
            var sonuc = service.GetById(99);

            // Assert
            Assert.Null(sonuc);
        }

        [Fact]
        public void Add_KaydiRepositoryeIletmeli()
        {
            // Arrange
            var kayit = new AuditLog
            {
                Id = 3,
                YapanKullaniciId = "test-user-1",
                EtkilenenKullaniciId = "test-user-2",
                Islem = "Kullanıcı Oluşturma",
                Aciklama = "Test kullanıcısı oluşturuldu.",
                Tarih = DateTime.Now
            };

            var mockRepository = new Mock<IAuditLogRepository>();

            var service = new AuditLogService(mockRepository.Object);

            // Act
            service.Add(kayit);

            // Assert
            mockRepository.Verify(
                x => x.Add(It.Is<AuditLog>(a =>
                    a.Islem == "Kullanıcı Oluşturma" &&
                    a.YapanKullaniciId == "test-user-1" &&
                    a.EtkilenenKullaniciId == "test-user-2"
                )),
                Times.Once
            );
        }


        [Fact]
        public void Getir_FiltrelenmisKayitlariGetirmeli()
        {
            // Arrange
            string islem = "Rol Değiştirme";

            DateTime baslangicTarihi = new DateTime(2026, 1, 1);
            DateTime bitisTarihi = new DateTime(2026, 12, 31);

            int sayfa = 1;
            int sayfaBoyutu = 10;

            var kayitlar = new List<AuditLog>
    {
        new AuditLog
        {
            Id = 1,
            Islem = "Rol Değiştirme",
            Aciklama = "Kullanıcının rolü değiştirildi."
        },
        new AuditLog
        {
            Id = 2,
            Islem = "Rol Değiştirme",
            Aciklama = "Editor rolü verildi."
        }
    };

            var mockRepository = new Mock<IAuditLogRepository>();

            mockRepository
                .Setup(x => x.Getir(
                    islem,
                    baslangicTarihi,
                    bitisTarihi,
                    sayfa,
                    sayfaBoyutu))
                .Returns(kayitlar);

            var service = new AuditLogService(mockRepository.Object);

            // Act
            var sonuc = service.Getir(
                islem,
                baslangicTarihi,
                bitisTarihi,
                sayfa,
                sayfaBoyutu);

            // Assert
            Assert.NotNull(sonuc);
            Assert.Equal(2, sonuc.Count);
            Assert.All(sonuc, x => Assert.Equal("Rol Değiştirme", x.Islem));

            mockRepository.Verify(
                x => x.Getir(
                    islem,
                    baslangicTarihi,
                    bitisTarihi,
                    sayfa,
                    sayfaBoyutu),
                Times.Once);
        }

        [Fact]
        public void ToplamKayitSayisi_DogruKayitSayisiniGetirmeli()
        {
            // Arrange
            string islem = "Rol Değiştirme";

            DateTime baslangicTarihi = new DateTime(2026, 1, 1);
            DateTime bitisTarihi = new DateTime(2026, 12, 31);

            int beklenenSayi = 5;

            var mockRepository = new Mock<IAuditLogRepository>();

            mockRepository
                .Setup(x => x.ToplamKayitSayisi(
                    islem,
                    baslangicTarihi,
                    bitisTarihi))
                .Returns(beklenenSayi);

            var service = new AuditLogService(mockRepository.Object);

            // Act
            var sonuc = service.ToplamKayitSayisi(
                islem,
                baslangicTarihi,
                bitisTarihi);

            // Assert
            Assert.Equal(beklenenSayi, sonuc);

            mockRepository.Verify(
                x => x.ToplamKayitSayisi(
                    islem,
                    baslangicTarihi,
                    bitisTarihi),
                Times.Once);
        }

    }
}
