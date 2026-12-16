using DataLayer.Interface;
using Entities;
using Moq;

namespace BusinessLayer.Tests
{
    // samostalni zadatak 1
    public class CategoryServiceTests
    {
        [Fact]
        public void Add_PostojeciNaziv_BacaIzuzetak()
        {
            Mock<ICategoryRepository> mock = new Mock<ICategoryRepository>();
            mock.Setup(r => r.GetByName("Pekara"))
                .Returns(new Category { IdCategory = 2, Name = "Pekara" });
            CategoryService service = new CategoryService(mock.Object);

            Assert.Throws<InvalidOperationException>(
                () => service.Add(new Category { Name = "Pekara" }));
            mock.Verify(r => r.Add(It.IsAny<Category>()), Times.Never());
        }
    }
}
