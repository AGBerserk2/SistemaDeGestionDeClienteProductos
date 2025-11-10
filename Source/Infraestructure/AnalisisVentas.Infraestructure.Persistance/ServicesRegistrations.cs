using AnalisisVentas.Infraestructure.Persistance.Repositories.DataWareHouse;
using AnalisisVentas.Infraestructure.Persistance.Repositories;
using AnalisisVentas.Core.Domain.Interfaces.DataWareHouse;
using AnalisisVentas.Infraestructure.Persistance.Context;
using Microsoft.Extensions.DependencyInjection;
using AnalisisVentas.Core.Domain.Interfaces.DB;
using AnalisisVentas.Core.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace AnalisisVentas.Infraestructure.Persistance
{
    public static class ServicesRegistrations
    {
        public static void AddPersistenceLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            #region Contexts
            var connectionString = config.GetConnectionString("DBConnection");
            services.AddDbContext<AppDbContext>(
              (serviceProvider, opt) =>
                {
                    opt.EnableSensitiveDataLogging();
                    opt.UseSqlServer(connectionString,
                    m => m.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));
                },
                contextLifetime: ServiceLifetime.Scoped,
                optionsLifetime: ServiceLifetime.Scoped
             );

            //DataWareHouse Context
            var connectionStringDataWareHouse = config.GetConnectionString("DataWareHouseConnection");
            services.AddDbContext<DataWareHouseDbContext>(
              (serviceProvider, opt) =>
                {
                    opt.EnableSensitiveDataLogging();
                    opt.UseSqlServer(connectionStringDataWareHouse,
                    m => m.MigrationsAssembly(typeof(DataWareHouseDbContext).Assembly.FullName));
                },
                contextLifetime: ServiceLifetime.Scoped,
                optionsLifetime: ServiceLifetime.Scoped
             );

            #endregion

            #region Repositories DB
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICustomersRepository, CustomersRepository>();
            services.AddScoped<IOrdersRepository, OrdersRepository>();
            services.AddScoped<Iorder_detailsRepository, order_detailsRepository>();
            services.AddScoped<IDataSourceRepository, DataSourceRepository>();
            #endregion

            #region Repositories DataWareHouse
            services.AddScoped<IDimProductRepository, DimProductRepository>();
            services.AddScoped<IDimCustomerRepository, DimCustomerRepository>();
            services.AddScoped<IDimCategoryRepository, DimCategoryRepository>();
            services.AddScoped<IDimDateRepository, DimDateRepository>();
            services.AddScoped<IDimDataSourceRepository, DimDataSourceRepository>();
            services.AddScoped<IFactSalesRepository, FactSalesRepository>();
            #endregion
        }
    }
}