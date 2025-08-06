namespace ShopService.Domain.Services.Requests
{
    public class CreatePurchaseRequest
    {
        public Guid UserId { get; set; }

        public List<PurchaseItemRequest> PurchaseItems { get; set; }
    }
}
