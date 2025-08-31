using JWTExample_.NETCore.Domain.Abstractions;
using JWTExample_.NETCore.Domain.DTOs;
using JWTExample_.NETCore.Domain.Models;

namespace JWTExample_.NETCore.Application.Services
{
    public class CustomerService : ICustomerService
    {
        public List<CustomerResponse> GetAllCustomers()
        {
            var customers = new List<Customer>
            {
                Customer.Create(Id: 1, Name: "Customer 1", Email: "customer1@app.com"),
                Customer.Create(Id: 2, Name: "Customer 2", Email: "customer2@app.com"),
                Customer.Create(Id: 3, Name: "Customer 2", Email: "customer2@app.com"),
            };

            return customers.Select(c => new CustomerResponse(c.Id, c.Name, c.Email)).ToList();
        }

    }
}
