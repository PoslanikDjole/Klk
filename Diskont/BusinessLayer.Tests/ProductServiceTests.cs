using DataLayer.Interface;
using Entities;
using Moq;

namespace BusinessLayer.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public void GetAvailable_VracaSamoProizvodeNaStanju()
        {
            // Arrange: lažni repozitorijum vraća tri proizvoda,
            // od kojih jedan nije na stanju
            Mock<IProductRepository> mock = new Mock<IProductRepository>();
            mock.Setup(r => r.GetAll()).Returns(new List<Product>
            {
                new Product { IdProduct = 1, Name = "Mleko 1l", Count = 40 },
                new Product { IdProduct = 2, Name = "Jogurt", Count = 0 },
                new Product { IdProduct = 3, Name = "Hleb", Count = 25 }
            });
            ProductService service = new ProductService(mock.Object);

            // Act
            List<Product> result = service.GetAvailable();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, p => Assert.True(p.Count > 0));
        }

        [Fact]
        public void Add_IspravanProizvod_UpisujeSeUBazu()
        {
            // Arrange
            Mock<IProductRepository> mock = new Mock<IProductRepository>();
            mock.Setup(r => r.Add(It.IsAny<Product>())).Returns(true);
            ProductService service = new ProductService(mock.Object);
            Product product = new Product
            {
                Name = "Kafa 200g", Price = 499, Count = 12, IdCategory = 3
            };

            // Act
            bool result = service.Add(product);

            // Assert: servis je vratio true i pozvao Add tačno jednom
            Assert.True(result);
            mock.Verify(r => r.Add(product), Times.Once());
        }

        [Fact]
        public void Add_PraznoIme_BacaIzuzetakINeUpisuje()
        {
            // Arrange
            Mock<IProductRepository> mock = new Mock<IProductRepository>();
            ProductService service = new ProductService(mock.Object);
            Product product = new Product
            {
                Name = "", Price = 499, Count = 12, IdCategory = 3
            };

            // Act i Assert
            ArgumentException ex =
                Assert.Throws<ArgumentException>(() => service.Add(product));
            Assert.Equal("Ime proizvoda je obavezno", ex.Message);
            mock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never());
        }

        // samostalni zadatak 2
        [Fact]
        public void Update_NepostojeciProizvod_BacaIzuzetak()
        {
            Mock<IProductRepository> mock = new Mock<IProductRepository>();
            mock.Setup(r => r.Get(99)).Returns((Product?)null);
            ProductService service = new ProductService(mock.Object);
            Product product = new Product
            {
                IdProduct = 99, Name = "Kafa 200g", Price = 499, Count = 12,
                IdCategory = 3
            };

            Assert.Throws<InvalidOperationException>(() => service.Update(product));
            mock.Verify(r => r.Update(It.IsAny<Product>()), Times.Never());
        }

        // samostalni zadatak 4
        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Add_CenaNijeVecaOdNule_BacaIzuzetak(decimal price)
        {
            Mock<IProductRepository> mock = new Mock<IProductRepository>();
            ProductService service = new ProductService(mock.Object);
            Product product = new Product
            {
                Name = "Kafa 200g", Price = price, Count = 12, IdCategory = 3
            };

            ArgumentException ex =
                Assert.Throws<ArgumentException>(() => service.Add(product));
            Assert.Equal("Cena mora biti veća od nule", ex.Message);
        }
    }
}
