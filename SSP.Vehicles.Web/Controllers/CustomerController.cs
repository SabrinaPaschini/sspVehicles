using Microsoft.AspNetCore.Mvc;
using SSP.Vehicles.Web.Models;
using SSP.Vehicles.Web.Repositories.Interfaces;
using SSP.Vehicles.Web.Repositories.Interfaces.Customers;

namespace SSP.Vehicles.Web.Controllers;

public class CustomerController : Controller
{
    
    private readonly ICustomerRepository _customerRepository;

    public CustomerController(ICustomerRepository customerRepository)
    {
        _customerRepository =  customerRepository;
    }

    [HttpGet]
    public IActionResult AddCustomer()
    {
        return View();
    }
}