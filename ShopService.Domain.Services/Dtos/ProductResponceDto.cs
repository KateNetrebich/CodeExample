using ShopService.Data.Entities.Enum;
using ShopService.Data.Entities;

namespace ShopService.Domain.Services.Dtos
{
    public class ProductResponceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public Guid Article { get; set; }
        public decimal Price { get; set; }

        public ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
    }
}
