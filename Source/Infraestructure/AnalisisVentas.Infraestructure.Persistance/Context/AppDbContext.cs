using System.Reflection;
using AnalisisVentas.Core.Domain.Entities.DB;
using Microsoft.EntityFrameworkCore;

namespace AnalisisVentas.Infraestructure.Persistance.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<order_details> OrderDetails { get; set; }
        public DbSet<DataSource> DataSources { get; set; }
        public DbSet<Category> Category { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
