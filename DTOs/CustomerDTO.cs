using E_Commerce.Models;

namespace E_Commerce.DTOs
{
    public class GetCustomerDTO
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }

    }

    public class Create_UpdateCustomerDTO
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string Password { get; set; }
        public required string ConfirmPassword { get; set; }

    }

    public class GetCustomerwithOrdersDTO
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }

        public IList<GetOrdersDTO>? Orders { get; set; }


    }
}
