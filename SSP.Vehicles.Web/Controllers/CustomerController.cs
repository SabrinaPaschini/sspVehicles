using Microsoft.AspNetCore.Mvc;
using SSP.Vehicles.Web.Models;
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

    [HttpPost]
    public IActionResult AddCustomer(Customer customer)
    {
        if (!ModelState.IsValid)
        {
            return View(customer);
        }

        var id = _customerRepository.AddCustomer(customer);
        return RedirectToAction(nameof(ListCustomers));
    }

    [HttpGet]
    public IActionResult ListCustomers()
    {
        var customers = _customerRepository.GetAll();
        return View(customers);
    }

    [HttpGet]
    public IActionResult EditCustomer(int id)
    {
        var customer = _customerRepository.GetCustomerById(id);

        if (customer is null)
        {
            return NotFound();
        }

        return View(customer);
    }

    [HttpPost]
    public IActionResult EditCustomer(Customer customer)
    {
        if (!ModelState.IsValid)
        {
            return View(customer);
        }

        var affectedRows = _customerRepository.UpdateCustomer(customer);

        if (affectedRows == 0)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(ListCustomers));
    }

    [HttpGet]
    public IActionResult DeleteCustomer(int id)
    {
        var customer = _customerRepository.GetCustomerById(id);

        if (customer is null)
        {
            return NotFound();
        }

        return View(customer);
    }

    [HttpPost]
    public IActionResult DeleteCustomer(Customer customer)
    {
        if (!ModelState.IsValid)
        {
            return View(customer);
        }

        var affectedRows = _customerRepository.DeleteCustomer(customer);

        if (affectedRows == 0)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(ListCustomers));
    }
}
