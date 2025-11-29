using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using GestaoResiduos.API.Data;

namespace GestaoResiduos.API.Tests
{
    // Custom factory that applies migrations and runs the conditional DataSeeder
    // before tests execute. Keeps migration/apply behavior out of production startup.
    public class TestingWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);

            builder.ConfigureServices(services =>
            {
                // Build a temporary provider to perform migrations and seeding
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();

                var scopedServices = scope.ServiceProvider;
                try
                {
                    var context = scopedServices.GetRequiredService<ApplicationDbContext>();
                    var logger = scopedServices.GetRequiredService<ILogger<TestingWebApplicationFactory>>();

                    // Apply migrations (useful for in-memory/Sqlite used by tests)
                    try
                    {
                        context.Database.Migrate();
                    }
                    catch (Exception migEx)
                    {
                        logger.LogWarning(migEx, "Migrations failed during test startup; attempting to continue.");
                    }

                    // Run conditional seeder
                    try
                    {
                        DataSeeder.SeedAsync(context, logger).GetAwaiter().GetResult();
                    }
                    catch (Exception seedEx)
                    {
                        logger.LogWarning(seedEx, "Seeding failed during test startup; attempting to continue.");
                    }
                }
                catch (Exception ex)
                {
                    var logger = sp.GetService<ILogger<TestingWebApplicationFactory>>();
                    logger?.LogError(ex, "Failed to initialize test database.");
                }
            });
        }
    }
}
