namespace ShopService.Domain.Services.Dtos
{
    public class UserPurchaseResponceDto
    {
        public Guid Number { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public ShortUserDto User {  get; set; }
    }
}
