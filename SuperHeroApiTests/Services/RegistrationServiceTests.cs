using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using SuperHeroApi.Data;
using SuperHeroApi.Services;

namespace SuperHeroApiTests.Services
{
    //public class FakeUserRepository : IUserRegistrationRepository
    //{
    //    public List<string> registeredEmails = new List<string>();
    //    public void CreateNew(string email)
    //    {
    //        registeredEmails.Add(email);
    //    }

    //    public UserRegistration Get(string email)
    //    {
    //        return registeredEmails.Contains(email) ? new UserRegistration(): null;
    //    }
    //}

    //public class FakeEmailService : IEmailService
    //{
    //    public bool MethodHasBeenCalled = true;
    //    public void SendEmail(string email)
    //    {
    //        MethodHasBeenCalled = true;
    //    }
    //}

    public class UserRegistrationTests : IDisposable
    {
        private RegistrationService sut;
        private ApplicationDbContext dbContext;
        private readonly SqliteConnection connection;
        private Mock<IEmailService> emailServiceMock = new Mock<IEmailService>();


        public UserRegistrationTests()
        {
            // One open in-memory SQLite connection keeps the database alive
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            dbContext = new ApplicationDbContext(options);
            dbContext.Database.EnsureCreated();

            sut = new RegistrationService(dbContext, emailServiceMock.Object);
        }

        public void Dispose()
        {
            dbContext.Dispose();
            connection.Dispose();
        }

        [Fact]
        public void When_registering_and_already_registered_should_fail()
        {
            // ARRANGE
            var userEmail = "stefan@hej.se";
            dbContext.SuperHeroes.Add(new SuperHeroApi.Models.SuperHero
            {
                FirstName = userEmail,
                City = userEmail,
                Name = userEmail,
                SurName = userEmail,
            });
            dbContext.SaveChanges();


            //ACT
            var result = sut.RegisterUser(userEmail);

            //ASSERT
            Assert.Equal(IRegistrationService.RegistrationStatus.AlreadyRegistered, result);
        }

        [Fact]
        public void When_registration_ok_user_is_saved()
        {
            //ARRANGE
            var email = "stefan@hej.se";
            dbContext.SuperHeroes.ExecuteDelete();

            //ACT
            sut.RegisterUser(email);

            //ASSERT
            Assert.True(dbContext.SuperHeroes.Any(u=>u.FirstName == email));
        }

        [Fact]
        public void When_registering_using_invalid_email_should_fail()
        {
            // ARRANGE

            // ACT
            var result = sut.RegisterUser("aaa@aaa.se");

            //ASSERT
            Assert.Equal(IRegistrationService.RegistrationStatus.WrongEmailDomain, result);
        }

        [Fact]
        public void When_registration_ok_email_is_sent()
        {
            //ARRANGE
            var email = "stefan@hej.se";
            dbContext.SuperHeroes.ExecuteDelete();
            //ACT
            sut.RegisterUser(email);

            //ASSERT
            emailServiceMock.Verify(e => e.SendEmail(email), Times.Once);


        }




    }
}
