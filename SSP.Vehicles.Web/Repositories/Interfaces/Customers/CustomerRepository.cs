using System.Data;
using Dapper;
using Microsoft.CodeAnalysis;
using SSP.Vehicles.Web.Models;
using SSP.Vehicles.Web.Data;
using SSP.Vehicles.Web.Repositories.Interfaces;

namespace SSP.Vehicles.Web.Repositories.Interfaces.Customers;

public class CustomerRepository : ICustomerRepository
{
    private readonly DapperContext _context;
    
    public CustomerRepository(DapperContext context)
    {
        _context = context;
    }
    public int AddCustomer(Customer customer)
    {
        using var connection = _context.CreateConnection();
        var parameters = new
        {
            customer.Name,
            customer.Email,
            customer.Phone,
            customer.Address,
            customer.City,
        };
    var id = connection.QuerySingle<int>
        (
        "ADD_Customer",
        parameters,
        commandType: CommandType.StoredProcedure
        );
    
        return id;
    }

    public IEnumerable<Customer> GetAll()
    {
        throw new NotImplementedException();
    }

    public Customer? GetCustomerById(int id)
    {
        throw new NotImplementedException();
    }

    public int UpdateCustomer(Vehicle vehicle)
    {
        throw new NotImplementedException();
    }

    public int DeleteCustomer(Vehicle vehicle)
    {
        throw new NotImplementedException();
    }
}