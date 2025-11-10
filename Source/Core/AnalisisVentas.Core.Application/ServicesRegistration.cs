using System.Reflection;
using AnalisisVentas.Core.Application.Interfaces.DataWareHouse;
using AnalisisVentas.Core.Application.Interfaces.DB;
using AnalisisVentas.Core.Application.Services.DataWareHouse;
using AnalisisVentas.Core.Application.Services.DB;
using Microsoft.Extensions.DependencyInjection;

namespace AnalisisVentas.Core.Application
{
    public static class ServicesRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            #region DB Services
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICustomersService, CustomersService>();
            services.AddScoped<IOrdersService, OrdersService>();
            services.AddScoped<IOrderDetailsService, OrderDetailsService>();
            services.AddScoped<IDataSourceService, DataSourceService>();
            services.AddScoped<ICategoryService, CategoryService>();
            #endregion


            #region DataWareHouse Services
            services.AddScoped<IFactSalesService, FactSalesService>();
            services.AddScoped<IDimDateService, DimDateService>();
            services.AddScoped<IDimProductsService, DimProductsService>();
            services.AddScoped<IDimCustomerService, DimCustomerService>();
            services.AddScoped<IDimCategoryService, DimCategoryService>();
            services.AddScoped<IDimDateService, DimDateService>();
            #endregion
        }
    }
}