namespace ShopService.Domain.Services.Dtos
{
    public class PurchaseResponceDto
    {
        public Guid Id { get; set; }
        public Guid Number { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }

        public Guid UserId { get; set; }

    }
}
