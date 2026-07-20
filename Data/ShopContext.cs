using Microsoft.EntityFrameworkCore;
using QuanLyCuaHang.Models;

namespace QuanLyCuaHang.Data;

public class ShopContext : DbContext 
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Shipper> Shippers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "Server=localhost;Port=3306;Database=quanlycuahang;User=root;Password=;";
        
        optionsBuilder
            .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
            .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information); 
    }
}