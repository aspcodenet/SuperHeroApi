// RAST TILL 11:30 - TILL KL 12 - lägga på databas
// kl 13:00 TESTA APIer på riktigt!!!

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SuperHeroApi.Data;
using SuperHeroApi.Models;
using SuperHeroApi.Services;

namespace SuperHeroApi.Controllers
{
    [Route("api/[controller]")]  //prefix för URL  - "api/superhero" - HTTP GET (i webläsaren surfar)
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        private SuperHeroService superHeroService;
        //private ISuperHeroRepository superHeroRepository;
        //private readonly ApplicationDbContext dbContext; // DBCONTEXT IMPLEMENTERAR Repository Pattern

        public SuperHeroController(SuperHeroService superHeroService)
        {
            this.superHeroService = superHeroService;
        }

        // LISTA ALLA HEROS
        [HttpGet] // api/superhero
        public async Task<ActionResult<List<SuperHero>>> GetAll()
        {
            return Ok(superHeroService.GetAllSuperHeroes()); // listan returneras som JSON och statuskod 200 OK
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<SuperHero>> Delete(int id)
        {
            bool deleted = superHeroService.DeleteSuperHero(id);
            if (!deleted)
            {
                return NotFound(); // 404
            }
            return NoContent(); // 204 No Content
        }


        // Vad händer?  returvärdet , validering!!!

        [HttpPut("{id}")]
        public async Task<ActionResult<SuperHero>> UpdateHero(int id, UpdateSuperHero updateHero)
        {
            var updatedHero = superHeroService.UpdateSuperHero(new SuperHero
            {
                Id = id,
                Name = updateHero.Name,
                FirstName = updateHero.FirstName,
                SurName = updateHero.SurName,
                City = updateHero.City
            });
            return NoContent(); // 204 No Content
        }



        [HttpPost] // /api/superhero
        public async Task<ActionResult<SuperHero>> CreateNew(NewSuperHero newHero) // Skapa en ny - och den nya ska returneras
        {
            var hero = new SuperHero
            {
//                Id = heroes.Max(h => h.Id) + 1, // auto increment sötts från databasen
                Name = newHero.Name,
                FirstName = newHero.FirstName,
                SurName = newHero.SurName,
                City = newHero.City
            };
            superHeroService.CreateSuperHero(hero);
            return CreatedAtAction(nameof(GetOne), new { id = hero.Id }, hero); // 201 Created
        }


        [HttpGet("{id:int}")] // api/superhero/2 
        public async Task<ActionResult<SuperHero>> GetOne(int id)
        {

            var hero = superHeroService.GetSuperHeroById(id);
            if(hero == null)
            {
                // returnera felkod 404
                return NotFound();
            }
            return Ok(hero); // 200
        }
    }
}
