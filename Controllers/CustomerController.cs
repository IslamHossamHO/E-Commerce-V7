using E_Commerce.DTOs;
using E_Commerce.Models;
using E_Commerce.Repositories.Generic;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IGenericRepo<Customer> _customerRepo;

        public CustomerController(IGenericRepo<Customer> customerRepo)
        {
            _customerRepo = customerRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerRepo.GetAll();

            var output = customers.Select(x => new GetCustomerDTO
            {
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
            }).ToList();

            return Ok(output);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerRepo.GetById(id);
            if (customer == null) return NotFound("Customer not found");

            var output = new GetCustomerDTO
            {
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
            };

            return Ok(output);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Create_UpdateCustomerDTO dto)
        {
            var newCustomer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword,
            };

            await _customerRepo.Create(newCustomer);
            return Ok("Done!");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Create_UpdateCustomerDTO dto)
        {
            var customer = await _customerRepo.GetById(id);
            if (customer == null) return NotFound("Customer not found");

            customer.Name = dto.Name;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;
            customer.Password = dto.Password;
            customer.ConfirmPassword = dto.ConfirmPassword;

            await _customerRepo.Update(customer);
            return Ok("Done!");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerRepo.GetById(id);
            if (customer == null) return NotFound();

            await _customerRepo.Delete(customer);
            return Ok("Done Ya basha");
        }
    }
}
