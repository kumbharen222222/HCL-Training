using Microsoft.EntityFrameworkCore;
using OrderManagement.Models;

namespace OrderManagement.Data;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
        
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

   protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Order>().Property(oi => oi.total).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Product>().Property(p => p.Stock).HasMaxLength(100);
        modelBuilder.Entity<Product>().HasIndex(p => p.Name).IsUnique();
        modelBuilder.Entity<OrderItem>().Ignore(oi => oi.LineTotal);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.orderItems)
            .WithOne(oi => oi.order)
            .HasForeignKey(oi => oi.orderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 10.99m, Stock = 100 },
            new Product { Id = 2, Name = "Wireless Mouse", Price = 19.99m, Stock = 50 },
            new Product { Id = 3, Name = "Keyboard", Price = 5.99m, Stock = 200 },
            new Product { Id = 4, Name = "Monitor", Price = 150.00m, Stock = 30 },
            new Product { Id = 5, Name = "USB-C Hub", Price = 25.00m, Stock = 75 }
        );
    }

}
