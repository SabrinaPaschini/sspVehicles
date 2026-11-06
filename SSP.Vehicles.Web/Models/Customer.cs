namespace SSP.Vehicles.Web.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public int Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public int isActive { get; set; }
}