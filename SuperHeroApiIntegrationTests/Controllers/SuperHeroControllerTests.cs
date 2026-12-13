using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SuperHeroApi;
using SuperHeroApi.Data;
using SuperHeroApi.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace SuperHeroApiIntegrationTests.Controllers
{
    public class SuperHeroControllerTests : IClassFixture<TestWebApplicationFactory<Program>>
    {
        private readonly TestWebApplicationFactory<Program> factory;
        private readonly HttpClient client;

        public SuperHeroControllerTests(TestWebApplicationFactory<Program> factory )
        {
            this.factory = factory;
            client = factory.CreateClient();
        }

        // ApplicationDbContext finns i appens DI-container. Skapa en scope från
        // factory.Services och hämta dbContext därifrån - då träffar du SAMMA
        // databas (samma öppna SQLite-connection) som API:t använder.
        private ApplicationDbContext CreateDbContext(IServiceScope scope)
        {
            return scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }

        [Fact]  // testet - hur många saker testar detta test? 2, en test = en anledning att faila
        public async Task GetAllHeroes_ReturnsOk()
        {
            // Arrange



            // Act
            var response = await client.GetAsync("/api/superhero");

            // Assert
            response.EnsureSuccessStatusCode(); // Status Code 200-299
        }

        [Fact]
        public async Task GetAllHeroes_ReturnsJson()
        {
            // Arrange



            // Act
            var response = await client.GetAsync("/api/superhero");

            // Assert
            Assert.Equal("application/json; charset=utf-8",
                response.Content.Headers.ContentType?.ToString());

            //brukar kunna testa json:en
        }

        // validering ?
        [Fact]
        public async Task CreateNew_WithShortName_ReturnsbadRequest()
        {
            // Arrange


            var newHero = new
            {
                Name = "A", // för kort
                FirstName = "Stefan",
                SurName = "Svensson",
                City = "Stockholm"
            };

            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(newHero), Encoding.UTF8, "application/json");
            
            //ACT
            var response = await client.PostAsync("/api/superhero", content);

            //ASSERT
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);




        }



        // End-to-end: rensa databasen, POST:a via HTTP och verifiera i databasen
        [Fact]
        public async Task CreateNew_WithOkValues_PersistsHeroInDatabase()
        {
            // Arrange - töm tabellen på alla superheros
            using (var scope = factory.Services.CreateScope())
            {
                var db = CreateDbContext(scope);
                db.SuperHeroes.RemoveRange(db.SuperHeroes);
                db.SaveChanges();
            }

            var newHero = new NewSuperHero
            {
                Name = "Stefan12345",
                FirstName = "Stefan",
                SurName = "Svensson",
                City = "Stockholm"
            };

            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(newHero), Encoding.UTF8, "application/json");

            // Act
            var response = await client.PostAsync("/api/superhero", content);

            // Assert - API:t svarade 201 Created
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            // Assert - och hjälten finns faktiskt i databasen (ny scope = ny DbContext)
            using (var scope = factory.Services.CreateScope())
            {
                var db = CreateDbContext(scope);
                var hero = db.SuperHeroes.FirstOrDefault(h => h.Name == newHero.Name);

                Assert.NotNull(hero);
                Assert.Equal(newHero.FirstName, hero!.FirstName);
                Assert.Equal(newHero.SurName, hero.SurName);
                Assert.Equal(newHero.City, hero.City);
                Assert.True(hero.Id > 0); // fick Id från databasen
            }
        }

        // validering ?
        [Fact]
        public async Task CreateNew_WitOkValues_ReturnsOk()
        {
            // Arrange


            var newHero = new
            {
                Name = "Stefan12345", // för kort
                FirstName = "Stefan",
                SurName = "Svensson",
                City = "Stockholm"
            };

            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(newHero), Encoding.UTF8, "application/json");

            //ACT
            var response = await client.PostAsync("/api/superhero", content);

            //ASSERT
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);




        }



    }
}
