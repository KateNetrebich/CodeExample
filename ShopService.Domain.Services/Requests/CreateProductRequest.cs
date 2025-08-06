using ShopService.Data.Entities.Enum;

namespace ShopService.Domain.Services.Requests
{
    public class CreateProductRequest
    {
        public string Name { get; set; }
        public Category Category { get; set; }
        public Guid Article { get; set; }
        public decimal Price { get; set; }
    }
}
