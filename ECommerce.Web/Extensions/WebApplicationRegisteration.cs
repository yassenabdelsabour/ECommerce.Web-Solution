using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DbContexts;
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
            var DataIntializerService = Scope.ServiceProvider.GetRequiredService<IDataIntializer>();
           await DataIntializerService.IntializeAsync();
            return app;

        }
    }
}
