using Microsoft.EntityFrameworkCore;
using ShopService.Data.Context.DataContext.Interface;
using ShopService.Data.Entities;
using ShopService.Domain.Services.Repositories.Interface;

namespace ShopService.Domain.Services.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDataContext _dataContext;
        public UserRepository(IDataContext dataContext) 
        {
            _dataContext = dataContext;
        }

        public async Task CreateUserAsync(User user)
        {
            await _dataContext.User.AddAsync(user);
            await _dataContext.SaveChangesAsync();
        }

        public async Task<List<User>> GetBirthdayUsersAsync(DateOnly date)
        {
            var users = await _dataContext.User
                .Where(x => x.Birthday.Day == date.Day && x.Birthday.Month == date.Month)
                .ToListAsync();
            return users;
        }

        public async Task<User> GetById(Guid id)
        {
            var user = await _dataContext.User
                .FirstOrDefaultAsync(x =>x.Id == id);
            return user;
        }
    }
}
