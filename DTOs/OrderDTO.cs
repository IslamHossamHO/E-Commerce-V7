using E_Commerce.Models;

namespace E_Commerce.DTOs
{
    public class GetOrdersDTO
    {
        public DateTime Date { get; set; }
        public double TotalPrice { get; set; }
        public int CustomerID { get; set; }
    }

    public class GetOrdersWithProductsDTO : GetOrdersDTO
    {
        public IList<GetProductDTO> Products { get; set; }

    }
}
