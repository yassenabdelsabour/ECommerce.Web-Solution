using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DbContexts;
using E_Commerce.Persistence.IdentityData.DbContext;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ECommerce.Web.Extensions
{
    public static class WebApplicationRegisteration
    {
        public static async Task<WebApplication> MigrateDatebaseAsync(this WebApplication app)
        {
           await using var Scope = app.Services.CreateAsyncScope();
            var DbContextsService = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var PendingMigrations = await DbContextsService.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
               await DbContextsService.Database.MigrateAsync();
            return app;
        }

        public static async Task<WebApplication> SeedDatebaseAsync(this WebApplication app)
        {
           await using var Scope = app.Services.CreateAsyncScope();
            var DataIntializerService = Scope.ServiceProvider.GetRequiredKeyedService<IDataIntializer>("Defaoult");
           await DataIntializerService.IntializeAsync();
            return app;

        }
        public static async Task<WebApplication> SeedIdentityDatebaseAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var DataIntializerService = Scope.ServiceProvider.GetRequiredKeyedService<IDataIntializer>("Identity");
            await DataIntializerService.IntializeAsync();
            return app;

        }
        public static async Task<WebApplication> IdentityDatebaseAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var DbContextsService = Scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
            var PendingMigrations = await DbContextsService.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
                await DbContextsService.Database.MigrateAsync();
            return app;
        }
    }
}
