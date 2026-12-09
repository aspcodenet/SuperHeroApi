using SuperHeroApi.Data;
using SuperHeroApi.Models;

namespace SuperHeroApi.Repositories
{
    public class SuperHeroRepository : ISuperHeroRepository
    {
        private readonly ApplicationDbContext dbContext;

        public SuperHeroRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public SuperHero Create(SuperHero hero)
        {
            dbContext.SuperHeroes.Add(hero);
            dbContext.SaveChanges();
            return hero;
        }

        public List<SuperHero> GetAll()
        {
            return this.dbContext.SuperHeroes.ToList();
        }

        public SuperHero? GetById(int id)
        {
            // SELECT * from BLA WHERE id=
            return dbContext.SuperHeroes.FirstOrDefault(h => h.Id == id);
        }

        public SuperHero? Update(SuperHero hero)
        {
            var existingHero = dbContext.SuperHeroes.FirstOrDefault(h => h.Id == hero.Id);
            if (existingHero == null)
            {
                return null; 
            }
            existingHero.Name = hero.Name;
            existingHero.FirstName = hero.FirstName;
            existingHero.SurName = hero.SurName;
            existingHero.City = hero.City;
            dbContext.SaveChanges();
            return existingHero;
        }

        public bool Delete(int id)
        {
            var hero = dbContext.SuperHeroes.FirstOrDefault(h => h.Id == id);
            if (hero == null)
            {
                return false;
            }
            dbContext.SuperHeroes.Remove(hero);
            dbContext.SaveChanges();
            return true;
        }
    }
}
