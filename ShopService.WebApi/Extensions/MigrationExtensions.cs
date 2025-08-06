using ShopService.Data.Context.DataContext.Interface;
using Microsoft.EntityFrameworkCore;

namespace KaterynaNetrebychTestTaskShopService.WebApi.Extensions
{
    public static class MigrationExtensions
    {
        public static async Task RunMigrations(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<IDataContext>();
            await db.Database.MigrateAsync();
        }
    }
}
