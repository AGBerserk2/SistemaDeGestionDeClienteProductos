using System.Reflection;
using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using Microsoft.EntityFrameworkCore;

namespace AnalisisVentas.Infraestructure.Persistance.Context
{
    public class DataWareHouseDbContext : DbContext
    {
        public DbSet<DimProduct> DimProducts { get; set; }
        public DbSet<DimCustomer> DimCustomers { get; set; }
        public DbSet<DimCategory> DimCategories { get; set; }
        public DbSet<DimDate> DimDates { get; set; }
        public DbSet<DimDataSource> DimDataSources { get; set; }
        public DbSet<FactSales> FactSales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
