using SSP.Vehicles.Web.Data;
using SSP.Vehicles.Web.Repositories;
using SSP.Vehicles.Web.Repositories.Interfaces;
using SSP.Vehicles.Web.Repositories.Interfaces.Customers;
using SSP.Vehicles.Web.Services.Interfaces;
using SSP.Vehicles.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<DapperContext>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IProviderRepository, ProviderRepository>();
builder.Services.AddScoped<ICustomerRepository,  CustomerRepository>();
builder.Services.AddHttpClient<IFipeService, FipeService>();

builder.Services.AddMvc().AddControllersAsServices().AddRazorRuntimeCompilation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
