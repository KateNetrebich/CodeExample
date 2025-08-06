using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ShopService.Data.Entities;

namespace ShopService.Data.Context.DataContext.Interface
{
    public interface IDataContext
    {
        DatabaseFacade Database { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        DbSet<User> User { get; set; }
        DbSet<Product> Product { get; set; }
        DbSet<Purchase> Purchases { get; set; }
        DbSet<PurchaseItem> PurchaseItem { get; set; }
    }
}
