using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Requests;

namespace ShopService.Domain.Services.Interface
{
    public interface IUserControllerService
    {
        Task<UserResponceDto> CreateUserAsync(CreateUserRequest request);
        Task<List<UserResponceDto>> GetUserAsync(GetUserRequest request);
    }
}
