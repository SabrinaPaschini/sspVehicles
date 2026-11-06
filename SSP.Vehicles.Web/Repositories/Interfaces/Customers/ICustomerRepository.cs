using SSP.Vehicles.Web.Models;

namespace SSP.Vehicles.Web.Repositories.Interfaces.Customers;

public interface ICustomerRepository
{
   int AddCustomer(Customer customer);
   IEnumerable<Customer> GetAll();
   Customer? GetCustomerById(int id);
   int UpdateCustomer(Vehicle vehicle);
   int DeleteCustomer(Vehicle vehicle);
}