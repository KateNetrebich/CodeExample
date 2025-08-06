using ShopService.Data.Entities;

namespace ShopService.Domain.Services.Repositories.Interface
{
    public interface IProductRepository
    {
        Task CreateProductAsync(Product product);
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> GetByIdAsync(IEnumerable<Guid> ids);
    }
}
