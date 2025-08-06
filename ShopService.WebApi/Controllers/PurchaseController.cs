using Microsoft.AspNetCore.Mvc;
using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Interface;
using ShopService.Domain.Services.Requests;

namespace ShopService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PurchaseController : ControllerBase
    {
        private readonly IPurchaseControllerService _purchaseControllerService;

        public PurchaseController(IPurchaseControllerService purchaseControllerService)
        {
            _purchaseControllerService = purchaseControllerService;
        }

        /// <summary>
        /// Creating new Purchase.
        /// </summary>
        /// <param name="request">Request to create Purchase</param>
        /// <returns>New Purchase Response Dto.</returns>
        /// <response code="200">Purchase created successfully.</response>
        [HttpPost("new-purchase")]
        [ProducesResponseType(typeof(PurchaseResponceDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreatePurchase([FromBody] CreatePurchaseRequest request)
        {
            var result = await _purchaseControllerService.CreatePurchaseAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// Get user Purchase.
        /// </summary>
        /// <param name="request">Get user Purchase for dates</param>
        /// <returns>User Dto</returns>
        /// <response code="200">Purchase get successfully.</response>
        [HttpPost("user-purchase")]
        [ProducesResponseType(typeof(UserPurchaseResponceDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserPurchase([FromBody] GetUserPurchaseRequest request)
        {
            var result = await _purchaseControllerService.GetUserPurchaseAsync(request);
            return Ok(result);
        }
    }
}
