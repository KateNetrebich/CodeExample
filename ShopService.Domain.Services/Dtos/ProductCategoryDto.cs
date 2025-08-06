using ShopService.Data.Entities.Enum;

namespace ShopService.Domain.Services.Dtos
{
    public class ProductCategoryDto
    {
        public Category Category { get; set; }
        public int Amount { get; set; }
    }
}
