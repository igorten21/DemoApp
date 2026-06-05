using Microsoft.EntityFrameworkCore;
using DemoApp.Models;

namespace DemoApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ЗАМЕНИ ПУТЬ НА ТОТ, ГДЕ ЛЕЖИТ ТВОЯ БАЗА .FDB
            optionsBuilder.UseFirebird("User=sysdba;Password=12345678;Database=localhost:/db/demo.fdb");
        }
    }
}