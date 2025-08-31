using JWTExample_.NETCore.Domain.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTExample_.NETCore.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _iCustomerService;
        public CustomerController(ICustomerService iCustomerService)
        {
            this._iCustomerService = iCustomerService;
        }

        [HttpGet]
        public IActionResult GetAllCustomers()
        {
            var customers = _iCustomerService.GetAllCustomers();
            return Ok(customers);
        }
    }
}
