using SuperHeroApi.Data;
using SuperHeroApi.Services;

public class RegistrationService : IRegistrationService
{
    private readonly ApplicationDbContext dbContext;
    private readonly IEmailService _emailService;

    public RegistrationService(ApplicationDbContext dbContext,
        IEmailService emailService)
    {
        this.dbContext = dbContext;
        _emailService = emailService;
    }


    public IRegistrationService.RegistrationStatus RegisterUser(string email)
    {
        if (!VerifyEmailDomain(email))
            return IRegistrationService.RegistrationStatus.WrongEmailDomain;

        if (UserExists(email))
            return IRegistrationService.RegistrationStatus.AlreadyRegistered;

        if (GetNumberOfRegistrationsToday() >= 10)
            return IRegistrationService.RegistrationStatus.TooManyRegistrationsToday;

        SaveUser(email);
        SendWelcomeEmailToUser(email);

        return IRegistrationService.RegistrationStatus.Ok;
    }
    // inte kontrollera ifall ett mail har skickats
    // kontrollera att vi anropat SendEmail metoden i IEmailService

    private void SendWelcomeEmailToUser(string email)
    {
        _emailService.SendEmail(email);
    }

    private void SaveUser(string email)
    {
        dbContext.SuperHeroes.Add(new SuperHeroApi.Models.SuperHero
        {
            City = email,
            FirstName = email,
            Name = email,
            SurName = email,
        });
        dbContext.SaveChanges();
    }

    private int GetNumberOfRegistrationsToday()
    {
        // _userRegistartionRepository.GetNumberOfRegistrationsToday()
        return 1;
    }

    private bool UserExists(string email)
    {
        return dbContext.SuperHeroes.Any(e => e.FirstName == email);
    }

    private bool VerifyEmailDomain(string email)
    {
        return (email.ToLower().EndsWith("@hej.se") || email.ToLower().EndsWith("@hej.com"));
    }
}
