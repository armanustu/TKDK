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
    public class DuyuruServiceTests
    {
        [Fact]
        public void GetAll_TumDuyurulariGetirmeli()
        {
            // Arrange
            var duyurular = new List<Duyuru>
            {
                new Duyuru { Id = 1, Aktif = true },
                new Duyuru { Id = 2, Aktif = false }
            };

            var mockRepository = new Mock<IDuyuruRepository>();

            mockRepository
                .Setup(x => x.GetAll())
                .Returns(duyurular);

            var service = new DuyuruService(mockRepository.Object);

            // Act
            var sonuc = service.GetAll();

            // Assert
            Assert.Equal(2, sonuc.Count);

            mockRepository.Verify(
                x => x.GetAll(),
                Times.Once);
        }

        [Fact]
        public void GetById_IdyeGoreDuyuruGetirmeli()
        {
            // Arrange
            var duyuru = new Duyuru
            {
                Id = 1,
                Aktif = true
            };

            var mockRepository = new Mock<IDuyuruRepository>();

            mockRepository
                .Setup(x => x.GetById(1))
                .Returns(duyuru);

            var service = new DuyuruService(mockRepository.Object);

            // Act
            var sonuc = service.GetById(1);

            // Assert
            Assert.NotNull(sonuc);
            Assert.Equal(1, sonuc.Id);

            mockRepository.Verify(
                x => x.GetById(1),
                Times.Once);
        }

        [Fact]
        public void Add_DuyuruyuRepositoryeIletmeli()
        {
            // Arrange
            var duyuru = new Duyuru
            {
                Id = 3,
                Aktif = true
            };

            var mockRepository = new Mock<IDuyuruRepository>();

            var service = new DuyuruService(mockRepository.Object);

            // Act
            service.Add(duyuru);

            // Assert
            mockRepository.Verify(
                x => x.Add(duyuru),
                Times.Once);
        }

        [Fact]
        public void Update_DuyuruyuRepositoryeIletmeli()
        {
            // Arrange
            var duyuru = new Duyuru
            {
                Id = 1,
                Aktif = true
            };

            var mockRepository = new Mock<IDuyuruRepository>();

            var service = new DuyuruService(mockRepository.Object);

            // Act
            service.Update(duyuru);

            // Assert
            mockRepository.Verify(
                x => x.Update(duyuru),
                Times.Once);
        }

        [Fact]
        public void Delete_DuyuruyuRepositoryeIletmeli()
        {
            // Arrange
            var duyuru = new Duyuru
            {
                Id = 1,
                Aktif = true
            };

            var mockRepository = new Mock<IDuyuruRepository>();

            var service = new DuyuruService(mockRepository.Object);

            // Act
            service.Delete(duyuru);

            // Assert
            mockRepository.Verify(
                x => x.Delete(duyuru),
                Times.Once);
        }

        [Fact]
        public void GetByKategori_SadeceAktifDuyurulariGetirmeli()
        {
            // Arrange
            var duyurular = new List<Duyuru>
            {
                new Duyuru { Id = 1, Aktif = true },
                new Duyuru { Id = 2, Aktif = false },
                new Duyuru { Id = 3, Aktif = true }
            };

            var mockRepository = new Mock<IDuyuruRepository>();

            mockRepository
                .Setup(x => x.GetByKategori("Destekler"))
                .Returns(duyurular);

            var service = new DuyuruService(mockRepository.Object);

            // Act
            var sonuc = service.GetByKategori("Destekler");

            // Assert
            Assert.Equal(2, sonuc.Count);
            Assert.All(sonuc, x => Assert.True(x.Aktif));

            mockRepository.Verify(
                x => x.GetByKategori("Destekler"),
                Times.Once);
        }

        [Fact]
        public void GetByKategori_AktifDuyuruYoksaBosListeDonmeli()
        {
            // Arrange
            var duyurular = new List<Duyuru>
            {
                new Duyuru { Id = 1, Aktif = false },
                new Duyuru { Id = 2, Aktif = false }
            };

            var mockRepository = new Mock<IDuyuruRepository>();

            mockRepository
                .Setup(x => x.GetByKategori("Haberler"))
                .Returns(duyurular);

            var service = new DuyuruService(mockRepository.Object);

            // Act
            var sonuc = service.GetByKategori("Haberler");

            // Assert
            Assert.Empty(sonuc);
        }
    }
}
