using JWTExample_.NETCore.Domain.DTOs;

namespace JWTExample_.NETCore.Domain.Abstractions
{
    public interface ICustomerService
    {
        List<CustomerResponse> GetAllCustomers();
    }
}
