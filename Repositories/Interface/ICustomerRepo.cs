using E_Commerce.Models;

namespace E_Commerce.Repositories.Interface
{
    public interface ICustomerRepo
    {
        Task<IEnumerable<Customer>> GetAllCustomers();
        Task<Customer> GetById(int id);
        Task Create(Customer customer);
        Task Update(Customer customer);
        Task Delete(int id);

    }
}
