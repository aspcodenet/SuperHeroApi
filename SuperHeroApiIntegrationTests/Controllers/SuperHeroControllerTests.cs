using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Identity.Client.NativeInterop;
using SuperHeroApi;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace SuperHeroApiIntegrationTests.Controllers
{
    public class SuperHeroControllerTests : IClassFixture<TestWebApplicationFactory<Program>>
    {
        private readonly HttpClient client;

        public SuperHeroControllerTests(TestWebApplicationFactory<Program> factory )
        {
            client = factory.CreateClient();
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
