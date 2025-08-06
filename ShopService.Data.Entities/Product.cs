
using ShopService.Data.Entities.Enum;

namespace ShopService.Data.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public Category Category { get; set; }
        public Guid Article {  get; set; }
        public decimal Price { get; set; }

        public ICollection<PurchaseItem>? PurchaseItems { get; set; } = new List<PurchaseItem>();
    }
}
