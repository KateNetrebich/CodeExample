using AutoMapper;
using ShopService.Data.Entities;
using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Interface;
using ShopService.Domain.Services.Repositories.Interface;
using ShopService.Domain.Services.Requests;

namespace ShopService.Domain.Services.ControllerService
{
    public class ProductControllerІService : IProductControllerІService
    {
        private readonly IProductRepository _productRepository;
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public ProductControllerІService(IProductRepository productRepository,
            IMapper mapper,
            IPurchaseRepository purchaseRepository,
            IUserRepository userRepository)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _purchaseRepository = purchaseRepository;
            _userRepository = userRepository;
        }

        public async Task<ProductResponceDto> CreateProductAsync(CreateProductRequest createProductRequest)
        {
            var product = new Product
            {
                Name = createProductRequest.Name,
                Price = createProductRequest.Price,
                Category = createProductRequest.Category,
                Article = createProductRequest.Article,
            };

            await _productRepository.CreateProductAsync(product);

            var productDto = _mapper.Map<ProductResponceDto>(product);

            return productDto;
        }

        public async Task<List<ProductResponceDto>> GetAllAsync()
        {
            var productList = await _productRepository.GetAllAsync();

            var dto = _mapper.Map<List<ProductResponceDto>>(productList);

            return dto;
        }

        public async Task<List<ProductCategoryDto>> GetPopularCategoriesByUserIdAsync(Guid userId)
        {
            var user = await _userRepository.GetById(userId);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            var items = await _purchaseRepository.GetItemsByUserId(userId);

            if (items == null)
            {
                throw new Exception("Items not found for this user");
            }

            var dto = _mapper.Map<List<ProductCategoryDto>>(items);

            return dto;
        }
    }
}
