namespace ShopService.Domain.Services.Requests
{
    public class CreateUserRequest
    {
        public string UserName { get; set; }
        public DateOnly Birthday { get; set; }
    }
}
