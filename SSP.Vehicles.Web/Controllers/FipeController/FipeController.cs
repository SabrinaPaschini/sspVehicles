using Microsoft.AspNetCore.Mvc;
using SSP.Vehicles.Web.Services.Interfaces;

namespace SSP.Vehicles.Web.Controllers.FipeController;

public class FipeController : Controller
{
    private readonly IFipeService _fipeService;

    public FipeController(IFipeService fipeService)
    {
        _fipeService = fipeService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetBrandsAsync()
    {
        var brands = await _fipeService.GetBrandsAsync();
        
        return Json(brands);
    }
}



