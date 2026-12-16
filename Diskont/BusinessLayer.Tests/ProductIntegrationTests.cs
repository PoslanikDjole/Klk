using DataLayer.Implementations;
using Entities;

namespace BusinessLayer.Tests
{
    // Integracioni test: pravi ProductRepository i prava baza DiskontDB.
    // Pre pokretanja baza mora da postoji (skripte iz foldera Database).
    public class ProductIntegrationTests
    {
        [Fact]
        [Trait("Category", "Integration")]
        public void GetAvailable_IzBaze_VracaSamoProizvodeNaStanju()
        {
            // Arrange: nema mock-a, servis radi sa pravim repozitorijumom
            ProductService service = new ProductService(new ProductRepository());

            // Act
            List<Product> result = service.GetAvailable();

            // Assert
            Assert.NotEmpty(result);
            Assert.All(result, p => Assert.True(p.Count > 0));
        }
    }
}
