using AutoMapper;
using ShopService.Data.Entities;
using ShopService.Domain.Services.Dtos;
using ShopService.Domain.Services.Interface;
using ShopService.Domain.Services.Repositories.Interface;
using ShopService.Domain.Services.Requests;

namespace ShopService.Domain.Services.ControllerService
{
    public class PurchaseControllerService : IPurchaseControllerService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPurchaseRepository  _purchaseRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public PurchaseControllerService(
            IUserRepository userRepository, 
            IPurchaseRepository purchaseRepository,
            IProductRepository productRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _purchaseRepository = purchaseRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<PurchaseResponceDto> CreatePurchaseAsync(CreatePurchaseRequest request)
        {
            var user = await _userRepository.GetById(request.UserId);
            if (user == null)
            {
                throw new Exception("User not found");
            }
                
            var productIds = request.PurchaseItems.Select(i => i.ProductId).ToList();
            var products = await _productRepository.GetByIdAsync(productIds);

            if (products.Count != request.PurchaseItems.Count)
            {
                throw new Exception("One or more products not found");
            }

            var purchase = new Purchase
            {
                User = user,
                Date = DateTime.UtcNow,
                Items = new List<PurchaseItem>(),
                Number = Guid.NewGuid(),
            };

            foreach (var item in request.PurchaseItems)
            {
                var product = products.First(p => p.Id == item.ProductId);

                var purchaseItem = new PurchaseItem
                {
                    Product = product,
                    Amount = item.Amount,
                    UnitPrice = product.Price
                };

                purchase.Items.Add(purchaseItem);
                purchase.TotalAmount += product.Price * item.Amount;
            }

            await _purchaseRepository.CreatePurchaseAsync(purchase);

            var dto = _mapper.Map<PurchaseResponceDto>(purchase);

            return dto;
        }

        public async Task<List<UserPurchaseResponceDto>> GetUserPurchaseAsync(GetUserPurchaseRequest request)
        {
            var user = await _userRepository.GetById(request.UserId);
            if (user == null)
            {
                throw new Exception("User not found");
            }

            var userPurchase = await _purchaseRepository.GetUserPurchaseAsync(request.UserId, request.DaysNumber);

            var dto = _mapper.Map<List<UserPurchaseResponceDto>>(userPurchase);

            return dto;
        }
    }
}
