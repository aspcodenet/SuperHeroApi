using Moq;
using SuperHeroApi.Services;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace SuperHeroApiTests.services
{
    //public class FakeUserRegistrationRepository : IUserRegistrationRepository
    //{
    //    public bool CreateNewIsCalled = false;
    //    public List<string> registeredEmails = new List<string>();

    //    public void CreateNew(string email)
    //    {
    //        CreateNewIsCalled = true;
    //        registeredEmails.Add(email);
    //    }

    //    public UserRegistration Get(string email)
    //    {
    //        return new UserRegistration();
    //    }
    //}

    //public class FakeEmaiLService : IEmailService
    //{
    //    public bool MethodHasBeenCalled;
    //    public void SendEmail(string email)
    //    {
    //        MethodHasBeenCalled = true;
    //    }
    //}

    public class RegistrationServiceTests
    {
        private RegistrationService sut;
        private Mock<IUserRegistrationRepository> userRegistrationRepositoryMock;
        private Mock<IEmailService> emailServiceMock;

        public RegistrationServiceTests()
        {
            // en repository = prata med databas
            // en emailservice kommer ju skicka ett mail
            // RegistrationService är INTE beroende av EmailService
            //                         beroende av NÅT som implementerar IEmaiLService interface
            // InterfaceImplementation istf klass = då kanm man byta ut implementationen

            userRegistrationRepositoryMock = new Mock<IUserRegistrationRepository>();
            emailServiceMock = new Mock<IEmailService>();
            sut = new RegistrationService(userRegistrationRepositoryMock.Object, emailServiceMock.Object);
        }

        [Fact]
        public void When_registering_using_invalid_email_should_fail()
        {
            // ARRANGE
            string email = "hej@bla.se";

            // ACT
            var result = sut.RegisterUser(email);

            //ASSERTEN
            Assert.Equal(IRegistrationService.RegistrationStatus.WrongEmailDomain, result);
            
        }

        [Fact]
        public void When_registering_and_already_registered_should_fail()
        {
            // ARRANGE
            var userEmail = "stefan@hej.se";
            // vi ska se till att userRepository returnerar new UserRegistration()
            userRegistrationRepositoryMock
                .Setup(u => u.Get(userEmail))
                .Returns(new UserRegistration());

            // public UserRegistartion Get(...){ return UserTegistration(); }

         
            // ACT
            var result = sut.RegisterUser(userEmail);

            // ASSERT
            Assert.Equal(IRegistrationService.RegistrationStatus.AlreadyRegistered, result);
        }
        [Fact]
        public void When_registration_ok_user_is_saved()
        {
            //ARRANGE
            var email = "stefan2@hej.se";

            //Säkerställa att  repot.Get(email) returnerat NULL
            userRegistrationRepositoryMock
                .Setup(u => u.Get(email))
                .Returns((UserRegistration)null);


            // ACT
            var result = sut.RegisterUser(email);

            // ASSERT
            Assert.Equal(IRegistrationService.RegistrationStatus.Ok, result);

            // 
            userRegistrationRepositoryMock.Verify(u => u.CreateNew(email), Times.Once);
            //userRegistrationRepositoryMock.Verify(u => u.CreateNew(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public void When_registration_ok_email_is_sent()
        {
            //ARRANGE
            var email = "stefan45453@hej.se";
            userRegistrationRepositoryMock
                .Setup(u => u.Get(email))
                .Returns((UserRegistration)null);

            //ACT
            sut.RegisterUser(email);

            //ASSERT
            //emailServiceMock.Verify(e => e.SendEmail(It.IsAny<string>()));

            emailServiceMock.Verify(e => e.SendEmail(email), Times.Once);

            //emailServiceMock.Verify(e => e.SendEmail(email), 1);


        }





    }
}
