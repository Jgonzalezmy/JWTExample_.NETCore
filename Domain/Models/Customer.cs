namespace JWTExample_.NETCore.Domain.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;

        public static Customer Create(int Id, string Name, string Email)
        {
            return new Customer
            {
                Id = Id,
                Name = Name,
                Email = Email
            };
        }
    }
}
