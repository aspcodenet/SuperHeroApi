using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SuperHeroApi;
using SuperHeroApi.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SuperHeroApiIntegrationTests
{
    public class TestWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        private SqliteConnection? connection = null;
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                // 1. Remove DbContext, DbContextOptions, and internal EF Core 10 provider configs (avoids EF1001)
                services.RemoveAll<ApplicationDbContext>();
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<DbContextOptions>();

                var configDescriptors = services
                    .Where(d => d.ServiceType.IsGenericType &&
                                d.ServiceType.GetGenericTypeDefinition().FullName ==
                                "Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration`1")
                    .ToList();

                foreach (var descriptor in configDescriptors)
                {
                    services.Remove(descriptor);
                }

                // 2. Keep a single in-memory SQLite connection open for the factory lifetime
                connection = new SqliteConnection("DataSource=:memory:");
                connection.Open();

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseSqlite(connection);
                    options.ConfigureWarnings(w =>
                            w.Ignore(RelationalEventId.PendingModelChangesWarning));
                });

                // 3. Ensure schema exists before Program.cs startup/seeding runs
                using var scope = services.BuildServiceProvider().CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            });
        }
    }
}
