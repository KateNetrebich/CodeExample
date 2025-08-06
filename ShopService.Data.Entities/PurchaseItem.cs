namespace ShopService.Data.Entities
{
    public class PurchaseItem : BaseEntity
    {
        public Guid PurchaseId { get; set; }
        public Purchase Purchase { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public int Amount { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => UnitPrice * Amount;
    }
}
