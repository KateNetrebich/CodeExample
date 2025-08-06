using ShopService.Data.Entities;

namespace ShopService.Domain.Services.Repositories.Interface
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        Task<List<User>> GetBirthdayUsersAsync(DateOnly date);
        Task<User> GetById(Guid id);
    }
}
