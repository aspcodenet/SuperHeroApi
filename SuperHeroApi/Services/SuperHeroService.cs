using Microsoft.Identity.Client;
using SuperHeroApi.Models;
using SuperHeroApi.Repositories;

namespace SuperHeroApi.Services
{
    public class SuperHeroService
    {
        private readonly ISuperHeroRepository superHeroRepository;

        public SuperHeroService(ISuperHeroRepository superHeroRepository)
        {
            this.superHeroRepository = superHeroRepository;
        }

        public List<SuperHero> GetAllSuperHeroes()
        {
            return superHeroRepository.GetAll();
        }

        public SuperHero? GetSuperHeroById(int id)
        {
            return superHeroRepository.GetById(id);
        }

        public SuperHero CreateSuperHero(SuperHero hero)
        {
            return superHeroRepository.Create(hero);
        }

        public SuperHero? UpdateSuperHero(SuperHero hero)
        {
            return superHeroRepository.Update(hero);
        }

        public bool DeleteSuperHero(int id)
        {
            return superHeroRepository.Delete(id);
        }
    }
}
