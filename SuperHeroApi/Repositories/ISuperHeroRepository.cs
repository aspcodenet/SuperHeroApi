using SuperHeroApi.Models;

namespace SuperHeroApi.Repositories
{
    public interface ISuperHeroRepository
    {
        List<SuperHero> GetAll();
        SuperHero? GetById(int id);
        SuperHero Create(SuperHero hero);
        SuperHero? Update(SuperHero hero);

        bool Delete(int id);
    }
}
