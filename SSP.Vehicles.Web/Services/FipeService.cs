using SSP.Vehicles.Web.Models;
using SSP.Vehicles.Web.Services.Interfaces;

namespace SSP.Vehicles.Web.Services;

public class FipeService : IFipeService
{
    private readonly HttpClient _httpClient; // field, se fosse algo do banco seria dapperContext

    public FipeService(HttpClient httpClient) // constructor aqui 
    {
        _httpClient = httpClient;
    }
    public async Task<List<FipeBrand>> GetBrandsAsync()
    {
        string url = "https://fipe.parallelum.com.br/api/v2/cars/brands";
        
        var brands = await _httpClient.GetFromJsonAsync<List<FipeBrand>>(url); 

        return brands ?? new List<FipeBrand>();
    }
}
