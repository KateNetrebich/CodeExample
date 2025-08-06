using Microsoft.AspNetCore.Mvc;
using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Interface;
using ShopService.Domain.Services.Requests;

namespace ShopService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductControllerІService _service;

        public ProductController(IProductControllerІService service)
        {
            _service = service;
        }

        /// <summary>
        /// Creating new product.
        /// </summary>
        /// <param name="request">Request to create product</param>
        /// <returns>New Product Response Dto.</returns>
        /// <response code="200">Product created successfully.</response>
        [HttpPost("new-product")]
        [ProducesResponseType(typeof(ProductResponceDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            var result = await _service.CreateProductAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// Get all products.
        /// </summary>
        /// <returns>ProductList</returns>
        /// <response code="200">Product get successfully.</response>
        [HttpGet("all-products")]
        [ProducesResponseType(typeof(ProductResponceDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// Get popular products.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>ProductList</returns>
        /// <response code="200">Product get successfully.</response>
        [HttpGet("popular-products/{userId}")]
        [ProducesResponseType(typeof(ProductResponceDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPopularCategories([FromRoute]Guid userId)
        {
            var categories = await _service.GetPopularCategoriesByUserIdAsync(userId);
            return Ok(categories);
        }
    }
}
