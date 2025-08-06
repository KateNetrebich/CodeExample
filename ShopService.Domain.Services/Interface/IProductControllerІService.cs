using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Requests;
using System.Runtime.InteropServices;

namespace ShopService.Domain.Services.Interface
{
    public interface IProductControllerІService
    {
        Task<ProductResponceDto> CreateProductAsync(CreateProductRequest createProductRequest);
        Task<List<ProductResponceDto>> GetAllAsync();
        Task<List<ProductCategoryDto>> GetPopularCategoriesByUserIdAsync(Guid userId);
    }
}
