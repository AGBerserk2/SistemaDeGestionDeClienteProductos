using AnalisisVentas.Core.Application.Interfaces.Services;
using AnalisisVentas.Core.Application.Services.Api;
using AnalisisVentas.Core.Domain.Interfaces.Api;
using AnalisisVentas.Infrastructure.Persistance.Repositories.Api;
using AutoMapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ======= Configuración base de la API externa =======
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://tu-api-base-url.com/api";

// ======= Repositorios de API =======
builder.Services.AddHttpClient<ICategoryApiRepository, CategoryApiRepository>(client =>
{
    client.BaseAddress = new Uri($"{apiBaseUrl}/categories/");
});

builder.Services.AddHttpClient<IProductApiRepository, ProductApiRepository>(client =>
{
    client.BaseAddress = new Uri($"{apiBaseUrl}/products/");
});

builder.Services.AddHttpClient<IOrdersApiRepository, OrdersApiRepository>(client =>
{
    client.BaseAddress = new Uri($"{apiBaseUrl}/orders/");
});

builder.Services.AddHttpClient<ICustomersApiRepository, CustomersApiRepository>(client =>
{
    client.BaseAddress = new Uri($"{apiBaseUrl}/customers/");
});

builder.Services.AddHttpClient<IOrderDetailsApiRepository, OrderDetailsApiRepository>(client =>
{
    client.BaseAddress = new Uri($"{apiBaseUrl}/orderdetails/");
});

// ======= Servicios de API =======
builder.Services.AddScoped<ICategoryApiService, CategoryApiService>();
builder.Services.AddScoped<IProductApiService, ProductApiService>();
builder.Services.AddScoped<ICustomersApiService, CustomersApiService>();
builder.Services.AddScoped<IOrdersApiService, OrdersApiService>();
builder.Services.AddScoped<IOrderDetailsApiService, OrderDetailsApiService>();

// ======= AutoMapper =======

var app = builder.Build();

// ======= Configuración del pipeline =======
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
