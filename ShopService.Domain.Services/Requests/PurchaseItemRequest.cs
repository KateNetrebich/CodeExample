namespace ShopService.Domain.Services.Requests
{
    public class PurchaseItemRequest
    {
        public Guid ProductId { get; set; }
        public int Amount { get; set; }
    }
}
