namespace ShopService.Data.Entities
{
    public class Purchase : BaseEntity
    {
        public Guid Number { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public ICollection<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
    }
}
