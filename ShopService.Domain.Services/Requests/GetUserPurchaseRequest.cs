namespace ShopService.Domain.Services.Requests
{
    public class GetUserPurchaseRequest
    {
        public Guid UserId { get; set; }
        public int DaysNumber { get; set; }
    }
}
