using Microsoft.EntityFrameworkCore;
using MyMes.Domain.ExternalMessagesQue;
using MyMes.Domain.Product;
using MyMes.Domain.WMS;
using Version = MyMes.Domain.Product.Version;

namespace MyMes.Infrastructure.Context
{
    public class MyMesContext : DbContext
    {
        public MyMesContext(DbContextOptions<MyMesContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Bom> Boms { get; set; }
        public DbSet<Version> Versions { get; set; }
        public DbSet<Packaging> Packagings { get; set; }
        public DbSet<ExternalMessagesQue> ExternalMessagesQues { get; set; }
        public DbSet<ExternalMessagesQueSetting> ExternalMessagesQueSettings { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Container> Containers { get; set; }
        public DbSet<Lot> Lots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bom>()
                .Property(b => b.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Packaging>()
                .Property(p => p.GrossWeightKg)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Bom>()
                .HasOne(b => b.Product)
                .WithMany(p => p.Bom)
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Bom>()
                .HasOne(b => b.ComponentProduct)
                .WithMany()
                .HasForeignKey(b => b.ComponentProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExternalMessagesQue>()
                .Property(x => x.ExternalMessagesQueStatus)
                .HasDefaultValue(ExternalMessagesQueStatuses.NEW);

            modelBuilder.Entity<ExternalMessagesQue>()
                .Property(x => x.IsProcessed)
                .HasDefaultValue(false);

            modelBuilder.Entity<ExternalMessagesQue>()
                .Property(x => x.IsError)
                .HasDefaultValue(false);
        }
    }
}
