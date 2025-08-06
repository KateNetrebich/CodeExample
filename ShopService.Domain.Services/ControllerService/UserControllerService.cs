using AutoMapper;
using ShopService.Data.Entities;
using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Interface;
using ShopService.Domain.Services.Repositories.Interface;
using ShopService.Domain.Services.Requests;

namespace ShopService.Domain.Services.ControllerService
{
    public class UserControllerService : IUserControllerService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserControllerService(IUserRepository userRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserResponceDto> CreateUserAsync(CreateUserRequest request)
        {
            var user = new User
            {
                UserName = request.UserName,
                Birthday = request.Birthday,
                DateOfRegistration = DateTime.UtcNow,
            };

            await _userRepository.CreateUserAsync(user);

            var userDto = _mapper.Map<UserResponceDto>(user);

            return userDto;
        }

        public async Task<List<UserResponceDto>> GetUserAsync(GetUserRequest request)
        {
            if(request.BirthDayToday == null)
            {
                throw new Exception("Date can not be null");
            }

            var userList = await _userRepository.GetBirthdayUsersAsync(request.BirthDayToday);

            var dtoList = _mapper.Map<List<UserResponceDto>>(userList);

            return dtoList;
        }
    }
}
