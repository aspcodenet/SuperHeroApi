using Microsoft.EntityFrameworkCore;
using SuperHeroApi.Models;

namespace SuperHeroApi.Data
{
    // repository pattern för varje  dbset
    // unitofwork -> transaktionsscope

    // Repositorys = wrappar ju dataaccess - 
    // Interface 
    // utbytbart!!!
    // har vi redan i DbConext -sqlserver/sqlite/mysql
    public class ApplicationDbContext : DbContext​
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<SuperHero> SuperHeroes { get; set; }
    }
}
