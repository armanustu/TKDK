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
    public class HaberServiceTests
    {
        [Fact]
        public void GetAll_TumHaberleriGetirmeli()
        {
            // Arrange
            var haberler = new List<Haber>
            {
                new Haber { Id = 1, Baslik = "Birinci Haber" },
                new Haber { Id = 2, Baslik = "İkinci Haber" }
            };

            var mockRepository = new Mock<IHaberRepository>();

            mockRepository
                .Setup(x => x.GetAll())
                .Returns(haberler);

            var service = new HaberService(mockRepository.Object);

            // Act
            var sonuc = service.GetAll();

            // Assert
            Assert.Equal(2, sonuc.Count);
            Assert.Equal("Birinci Haber", sonuc[0].Baslik);

            mockRepository.Verify(
                x => x.GetAll(),
                Times.Once);
        }

        [Fact]
        public void GetById_HaberVarsaHaberiGetirmeli()
        {
            // Arrange
            var haber = new Haber
            {
                Id = 1,
                Baslik = "Test Haberi"
            };

            var mockRepository = new Mock<IHaberRepository>();

            mockRepository
                .Setup(x => x.GetById(1))
                .Returns(haber);

            var service = new HaberService(mockRepository.Object);

            // Act
            var sonuc = service.GetById(1);

            // Assert
            Assert.NotNull(sonuc);
            Assert.Equal(1, sonuc.Id);
            Assert.Equal("Test Haberi", sonuc.Baslik);

            mockRepository.Verify(
                x => x.GetById(1),
                Times.Once);
        }

        [Fact]
        public void GetById_HaberYoksaNullDonmeli()
        {
            // Arrange
            var mockRepository = new Mock<IHaberRepository>();

            mockRepository
                .Setup(x => x.GetById(99))
                .Returns((Haber?)null);

            var service = new HaberService(mockRepository.Object);

            // Act
            var sonuc = service.GetById(99);

            // Assert
            Assert.Null(sonuc);
        }

        [Fact]
        public void Add_HaberiRepositoryeIletmeli()
        {
            // Arrange
            var haber = new Haber
            {
                Id = 1,
                Baslik = "Yeni Haber"
            };

            var mockRepository = new Mock<IHaberRepository>();

            var service = new HaberService(mockRepository.Object);

            // Act
            service.Add(haber);

            // Assert
            mockRepository.Verify(
                x => x.Add(haber),
                Times.Once);
        }

        [Fact]
        public void Update_HaberiRepositoryeIletmeli()
        {
            // Arrange
            var haber = new Haber
            {
                Id = 1,
                Baslik = "Güncellenmiş Haber"
            };

            var mockRepository = new Mock<IHaberRepository>();

            var service = new HaberService(mockRepository.Object);

            // Act
            service.Update(haber);

            // Assert
            mockRepository.Verify(
                x => x.Update(haber),
                Times.Once);
        }

        [Fact]
        public void Delete_HaberVarsaRepositorydenSilmeli()
        {
            // Arrange
            var haber = new Haber
            {
                Id = 1,
                Baslik = "Silinecek Haber"
            };

            var mockRepository = new Mock<IHaberRepository>();

            mockRepository
                .Setup(x => x.GetById(1))
                .Returns(haber);

            var service = new HaberService(mockRepository.Object);

            // Act
            service.Delete(1);

            // Assert
            mockRepository.Verify(
                x => x.GetById(1),
                Times.Once);

            mockRepository.Verify(
                x => x.Delete(haber),
                Times.Once);
        }

        [Fact]
        public void Delete_HaberYoksaSilmeIslemiYapmamali()
        {
            // Arrange
            var mockRepository = new Mock<IHaberRepository>();

            mockRepository
                .Setup(x => x.GetById(99))
                .Returns((Haber?)null);

            var service = new HaberService(mockRepository.Object);

            // Act
            service.Delete(99);

            // Assert
            mockRepository.Verify(
                x => x.GetById(99),
                Times.Once);

            mockRepository.Verify(
                x => x.Delete(It.IsAny<Haber>()),
                Times.Never);
        }
    }
}
