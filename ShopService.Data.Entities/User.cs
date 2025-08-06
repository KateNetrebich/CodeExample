namespace ShopService.Data.Entities
{
    public class User : BaseEntity
    {
        public DateTime DateOfRegistration { get; set; }
        public string UserName { get; set; }
        public DateOnly Birthday { get; set; }

        public List<Purchase>? Purchases { get; set; } = new List<Purchase>();
    }
}
