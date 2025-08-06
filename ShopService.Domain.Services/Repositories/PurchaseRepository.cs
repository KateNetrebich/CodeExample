using Microsoft.EntityFrameworkCore;
using ShopService.Data.Context.DataContext.Interface;
using ShopService.Data.Entities;
using ShopService.Data.Entities.Enum;
using ShopService.Domain.Services.Repositories.Interface;

namespace ShopService.Domain.Services.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly IDataContext _dataContext;

        public PurchaseRepository(IDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task CreatePurchaseAsync(Purchase purchase)
        {
            await _dataContext.Purchases.AddAsync(purchase);
            await _dataContext.SaveChangesAsync();
        }

        public async Task<List<Purchase>> GetUserPurchaseAsync(Guid userId, int daysAmount)
        {
            var dates = DateTime.UtcNow.AddDays(-daysAmount);

            var items = await _dataContext.Purchases
                .Where(x => x.UserId == userId 
                && x.Date >= dates)
                .ToListAsync();
            return items;
        }

        public async Task<IEnumerable<IGrouping<Category, PurchaseItem>>> GetItemsByUserId(Guid userId)
        {
            var groupedItems = await _dataContext.PurchaseItem
                .Include(x => x.Product)
                .Include(x => x.Purchase)
                .Where(p => p.Purchase.User.Id == userId)
                .GroupBy(p => p.Product.Category)
                .ToListAsync();

            return groupedItems;
        }
    }
}
