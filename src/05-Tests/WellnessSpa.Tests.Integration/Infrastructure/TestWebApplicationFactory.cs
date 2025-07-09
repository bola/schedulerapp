using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace WellnessSpa.Tests.Integration.Infrastructure
{
    public class TestWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the app's database context registration if it exists
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContext));

                if (descriptor != null)
                    services.Remove(descriptor);

                // Add in-memory database for testing
                services.AddEntityFrameworkInMemoryDatabase();
                services.AddDbContext<WellnessSpaDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });

                // Remove existing logging providers for cleaner test output
                services.RemoveAll(typeof(ILoggerProvider));

                // Build the service provider
                var sp = services.BuildServiceProvider();

                // Create a scope to obtain a reference to the database context
                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<WellnessSpaDbContext>();
                var logger = scopedServices.GetRequiredService<ILogger<TestWebApplicationFactory<TProgram>>>();

                // Ensure the database is created
                db.Database.EnsureCreated();

                try
                {
                    // Seed the database with test data
                    SeedTestData(db);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred seeding the " +
                        "database with test messages. Error: {Message}", ex.Message);
                }
            });

            builder.UseEnvironment("Testing");
        }

        private static void SeedTestData(WellnessSpaDbContext context)
        {
            // Add test tenant
            var testTenant = new Tenant
            {
                TenantId = 1,
                Name = "Test Spa",
                SubdomainId = "test-spa",
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            context.Tenants.Add(testTenant);

            // Add test client
            var testClient = new Client
            {
                ClientId = 1,
                TenantId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "+1234567890",
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            context.Clients.Add(testClient);

            // Add test staff
            var testStaff = new Staff
            {
                StaffId = 1,
                TenantId = 1,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                Phone = "+1234567891",
                Position = "Massage Therapist",
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            context.Staff.Add(testStaff);

            // Add test service
            var testService = new Service
            {
                ServiceId = 1,
                TenantId = 1,
                Name = "Deep Tissue Massage",
                Description = "60-minute deep tissue massage",
                Duration = 60,
                Price = 100.00m,
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            context.Services.Add(testService);

            // Add test resource
            var testResource = new Resource
            {
                ResourceId = 1,
                TenantId = 1,
                Name = "Massage Room 1",
                ResourceType = "Room",
                IsActive = true,
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            context.Resources.Add(testResource);

            context.SaveChanges();
        }
    }
}