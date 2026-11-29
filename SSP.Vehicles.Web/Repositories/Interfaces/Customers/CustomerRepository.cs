using System.Data;
using Dapper;
using SSP.Vehicles.Web.Models;
using SSP.Vehicles.Web.Data;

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
        "SP_ADD_Customer",
        parameters,
        commandType: CommandType.StoredProcedure
        );
    
        return id;
    }

    public IEnumerable<Customer> GetAll()
    {
        using var connection = _context.CreateConnection();
        return connection.Query<Customer>(
            "SP_LST_Customer",
            commandType: CommandType.StoredProcedure
        ).ToList();
    }

    public Customer? GetCustomerById(int id)
    {
        using var connection = _context.CreateConnection();
        return connection.QuerySingleOrDefault<Customer>(
            "SP_GET_CustomerById",
            new { CustomerId = id },
            commandType: CommandType.StoredProcedure
        );
    }

    public int UpdateCustomer(Customer customer)
    {
        using var connection = _context.CreateConnection();
        var parameters = new
        {
            customer.CustomerId,
            customer.Name,
            customer.Email,
            customer.Phone,
            customer.Address,
            customer.City
        };
        return connection.Execute(
            "SP_UPD_Customer",
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }

    public int DeleteCustomer(Customer customer)
    {
        using var connection = _context.CreateConnection();
        return connection.Execute(
            "SP_DEL_Customer",
            new { customer.CustomerId },
            commandType: CommandType.StoredProcedure
        );
    }
}
