using DataLayer.Interface;
using Entities;
using Moq;

namespace BusinessLayer.Tests
{
    public class UserServiceTests
    {
        // pomoćna metoda: ispravan korisnik koji se menja u pojedinim testovima
        private User CreateUser()
        {
            return new User
            {
                FirstName = "Marko",
                LastName = "Marković",
                Email = "  Marko.M@Example.com ",
                PasswordHash = "lozinka123"
            };
        }

        [Fact]
        public void Add_PostojeciEmail_BacaIzuzetak()
        {
            // Arrange: repozitorijum "već ima" korisnika sa tim e-mailom
            Mock<IUserRepository> mock = new Mock<IUserRepository>();
            mock.Setup(r => r.GetByEmail("marko.m@example.com"))
                .Returns(new User { IdUser = 5, Email = "marko.m@example.com" });
            UserService service = new UserService(mock.Object);

            // Act i Assert
            User user = CreateUser();
            InvalidOperationException ex =
                Assert.Throws<InvalidOperationException>(() => service.Add(user));
            Assert.Equal("Korisnik sa tim e-mailom već postoji", ex.Message);
            mock.Verify(r => r.Add(It.IsAny<User>()), Times.Never());
        }

        [Fact]
        public void Add_NoviKorisnik_PostavljaUloguStatusIEmail()
        {
            // Arrange: e-mail ne postoji u bazi
            Mock<IUserRepository> mock = new Mock<IUserRepository>();
            mock.Setup(r => r.GetByEmail(It.IsAny<string>())).Returns((User?)null);
            mock.Setup(r => r.Add(It.IsAny<User>())).Returns(true);
            UserService service = new UserService(mock.Object);
            User user = CreateUser();

            // Act
            bool result = service.Add(user);

            // Assert: servis je sam popunio podatke pre upisa
            Assert.True(result);
            Assert.Equal("marko.m@example.com", user.Email);
            Assert.True(user.Status);
            Assert.Equal(2, user.IdRole);
            mock.Verify(r => r.Add(user), Times.Once());
        }

        // samostalni zadatak 3
        [Fact]
        public void SetStatus_BlokiranjeKorisnika_CuvaStatusFalse()
        {
            Mock<IUserRepository> mock = new Mock<IUserRepository>();
            mock.Setup(r => r.Get(5))
                .Returns(new User { IdUser = 5, Status = true });
            mock.Setup(r => r.Update(It.IsAny<User>())).Returns(true);
            UserService service = new UserService(mock.Object);

            bool result = service.SetStatus(5, false);

            Assert.True(result);
            mock.Verify(r => r.Update(It.Is<User>(u => u.IdUser == 5 && !u.Status)),
                Times.Once());
        }
    }
}
