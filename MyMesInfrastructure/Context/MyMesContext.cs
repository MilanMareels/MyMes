using Microsoft.EntityFrameworkCore;
using MyMesInfrastructure.Domain.Product;

namespace MyMesInfrastructure.Context
{
    public class MyMesContext : DbContext
    {
        public MyMesContext(DbContextOptions<MyMesContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
