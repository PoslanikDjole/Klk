namespace BlazorApp.Models
{
    // Isti oblik kao WebApi/Dto/RegisterUserRequest.cs: šta server očekuje
    public class RegisterUserRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
