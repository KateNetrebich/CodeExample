using ShopService.Data.Entities;

namespace ShopService.Domain.Services.Dtos
{
    public class UserResponceDto
    {
        public Guid Id { get; set; }
        public DateTime DateOfRegistration { get; set; }
        public string UserName { get; set; }
        public DateOnly Birthday { get; set; }
    }
}
