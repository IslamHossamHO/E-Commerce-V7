using E_Commerce.Data;
using E_Commerce.Models;
using E_Commerce.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Repositories.Implementation
{
    public class CustomerRepo : ICustomerRepo
    {
        private readonly AppDbContext _context;

        public CustomerRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task Create(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                throw new Exception("Customer Not Found");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Customer>> GetAllCustomers()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                throw new Exception("Customer Not Found");

            return customer;
        }

        public async Task Update(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

    }
}
