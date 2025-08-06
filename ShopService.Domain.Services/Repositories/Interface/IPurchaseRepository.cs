using ShopService.Data.Entities;
using ShopService.Data.Entities.Enum;

namespace ShopService.Domain.Services.Repositories.Interface
{
    public interface IPurchaseRepository
    {
        Task CreatePurchaseAsync(Purchase purchase);
        Task<List<Purchase>> GetUserPurchaseAsync(Guid userId, int daysAmount);
        Task<IEnumerable<IGrouping<Category, PurchaseItem>>> GetItemsByUserId(Guid userId);
    }
}
