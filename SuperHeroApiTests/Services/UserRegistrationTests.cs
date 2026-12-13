using Moq;
using SuperHeroApi.Services;
using System;
using System.Collections.Generic;
using System.Text;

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

    public class UserRegistrationTests
    {
        private RegistrationService sut;
        private Mock<IUserRegistrationRepository> userRepositoryMock = new Mock<IUserRegistrationRepository>();
        private Mock<IEmailService> emailServiceMock = new Mock<IEmailService>();


        public UserRegistrationTests()
        {
            sut = new RegistrationService(userRepositoryMock.Object, emailServiceMock.Object);
        }

        [Fact]
        public void When_registering_and_already_registered_should_fail()
        {
            // ARRANGE
            var userEmail = "stefan@hej.se";
            userRepositoryMock
                    .Setup(u => u.Get(userEmail))
                    .Returns( new UserRegistration() );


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
            userRepositoryMock
                    .Setup(u => u.Get(email))
                    .Returns((UserRegistration)null);

            //ACT
            sut.RegisterUser(email);

            //ASSERT
            userRepositoryMock.Verify(u => u.CreateNew(email), Times.Once);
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
            userRepositoryMock
                    .Setup(u => u.Get(email))
                    .Returns((UserRegistration)null);

            //ACT
            sut.RegisterUser(email);

            //ASSERT
            emailServiceMock.Verify(e=>e.SendEmail(email), Times.Once);


        }




    }
}
