using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Requests;

namespace ShopService.Domain.Services.Interface
{
    public interface IPurchaseControllerService
    {
        Task<PurchaseResponceDto> CreatePurchaseAsync(CreatePurchaseRequest request);
        Task<List<UserPurchaseResponceDto>> GetUserPurchaseAsync(GetUserPurchaseRequest request);
    }
}
