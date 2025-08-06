using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Interface;
using ShopService.Domain.Services.Requests;

namespace KaterynaNetrebychTestTaskShopService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserControllerService _userControllerService;
        public UserController(IUserControllerService userControllerService)
        {
            _userControllerService = userControllerService;
        }

        /// <summary>
        /// Creating new user.
        /// </summary>
        /// <param name="request">Request to create user</param>
        /// <returns>New User Response Dto.</returns>
        /// <response code="200">User created successfully.</response>
        [HttpPost("new-user")]
        [ProducesResponseType(typeof(UserResponceDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateSystemUser([FromBody] CreateUserRequest request)
        {
            var result = await _userControllerService.CreateUserAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// Get users Birthday today.
        /// </summary>
        /// <param name="request">Request to get users</param>
        /// <returns>Users.</returns>
        /// <response code="200">User get successfully.</response>
        [HttpGet("birthday")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUsersWithBirthdayTodayUser([FromQuery] GetUserRequest request)
        {
            var result = await _userControllerService.GetUserAsync(request);
            return Ok(result);
        }
    }
}
