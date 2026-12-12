using SSP.Vehicles.Web.Models;

namespace SSP.Vehicles.Web.Services.Interfaces;
    
public interface IFipeService
{
    Task<List<FipeBrand>> GetBrandsAsync(); // consulta das marcas, assincronas  
}


