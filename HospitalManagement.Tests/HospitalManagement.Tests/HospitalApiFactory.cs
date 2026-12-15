
using HospitalManagement.API.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HospitalManagement.Tests
{
    public class HospitalApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove SQL Server database registrations
                services.RemoveAll<HospitalDbContext>();
                services.RemoveAll<DbContextOptions<HospitalDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<HospitalDbContext>>();

                // Register InMemory database for integration tests
                services.AddDbContext<HospitalDbContext>(options =>
                {
                    options.UseInMemoryDatabase("HospitalTestDatabase");
                });
            });
        }
    }
}
