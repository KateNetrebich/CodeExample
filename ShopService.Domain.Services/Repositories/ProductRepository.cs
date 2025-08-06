using Microsoft.EntityFrameworkCore;
using ShopService.Data.Context.DataContext.Interface;
using ShopService.Data.Entities;
using ShopService.Domain.Services.Repositories.Interface;

namespace ShopService.Domain.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDataContext _dataContext;

        public ProductRepository(IDataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task CreateProductAsync(Product product)
        {
            await _dataContext.Product.AddAsync(product);
            await _dataContext.SaveChangesAsync();
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var list = await _dataContext.Product.ToListAsync();
            return list;
        }

        public async Task<List<Product>> GetByIdAsync(IEnumerable<Guid> ids)
        {
            var products = await _dataContext.Product
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();
            return products;
        }
    }
}
