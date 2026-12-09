using Microsoft.EntityFrameworkCore;
using SuperHeroApi.Models;

namespace SuperHeroApi.Data
{
    public class DataInitializer
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IHostEnvironment env;

        public DataInitializer(ApplicationDbContext dbContext, IHostEnvironment env)
        {
            this.dbContext = dbContext;
            this.env = env;
        }

        public void MigrateData()
        {
            //if running tests do Testing
            if (env.IsEnvironment("Testing"))
            {
                return;
            }
            dbContext.Database.Migrate();
            SeedData(); 
            dbContext.SaveChanges();
        }

        public void SeedData()
        {
            if (!dbContext.SuperHeroes.Any(e => e.Name == "Thor"))
            {
                dbContext.Add(new SuperHero
                {
                    Name = "Thor",
                    FirstName = "Thor",
                    SurName = "Odinson",
                    City = "Asgard"
                });
            }
        }

    }
}
