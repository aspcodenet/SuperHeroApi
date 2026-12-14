using SuperHeroApi.Services;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace SuperHeroApiTests.services
{
    public class FakeUserRegistrationRepository : IUserRegistrationRepository
    {
        public bool CreateNewIsCalled = false;
        public List<string> registeredEmails = new List<string>();

        public void CreateNew(string email)
        {
            CreateNewIsCalled = true;
            registeredEmails.Add(email);
        }

        public UserRegistration Get(string email)
        {
            return registeredEmails.Contains(email) ? new UserRegistration() : null;
        }
    }

    public class FakeEmaiLService : IEmailService
    {
        public bool MethodHasBeenCalled;
        public void SendEmail(string email)
        {
            MethodHasBeenCalled = true;
        }
    }

    public class RegistrationServiceTests
    {
        private RegistrationService sut;
        private FakeUserRegistrationRepository fakeUserRegistrationRepository;
        private FakeEmaiLService fakeEmaiLService;

        public RegistrationServiceTests()
        {
            // en repository = prata med databas
            // en emailservice kommer ju skicka ett mail
            // RegistrationService är INTE beroende av EmailService
            //                         beroende av NÅT som implementerar IEmaiLService interface
            // InterfaceImplementation istf klass = då kanm man byta ut implementationen

            fakeUserRegistrationRepository = new FakeUserRegistrationRepository();
            fakeEmaiLService = new FakeEmaiLService();
            sut = new RegistrationService(fakeUserRegistrationRepository, fakeEmaiLService);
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
            fakeUserRegistrationRepository.CreateNew(userEmail);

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
            fakeUserRegistrationRepository.registeredEmails.Clear();
            fakeUserRegistrationRepository.CreateNewIsCalled = false;

            // ACT
            var result = sut.RegisterUser(email);

            // ASSERT
            Assert.Equal(IRegistrationService.RegistrationStatus.Ok, result);

            // 
            Assert.True(fakeUserRegistrationRepository.CreateNewIsCalled);
        }

        [Fact]
        public void When_registration_ok_email_is_sent()
        {
            //ARRANGE
            var email = "stefan45453@hej.se";
            fakeUserRegistrationRepository.registeredEmails.Clear();
            fakeEmaiLService.MethodHasBeenCalled = false;

            //ACT
            sut.RegisterUser(email);

            //ASSERT
            Assert.True(fakeEmaiLService.MethodHasBeenCalled);


        }





    }
}
