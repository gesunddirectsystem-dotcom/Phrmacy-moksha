using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Models;
using Pharmacy_system.Models;
using YourNamespace.Models;

namespace Pharmacy_system.Appdbcontext
{
    public class PharmacyDbContext : DbContext
    {
        public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Order <-> Product Many-to-Many
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Products)
                .WithMany(p => p.Orders)
                .UsingEntity<Dictionary<string, object>>(
                    "OrderProduct",
                    j => j.HasOne<Product>().WithMany().HasForeignKey("ProductId"),
                    j => j.HasOne<Order>().WithMany().HasForeignKey("OrderId"),
                    j =>
                    {
                        j.Property<int>("Quantity").HasDefaultValue(1);
                        j.Property<decimal>("UnitPrice").HasColumnType("decimal(10,2)");
                    });

            // User <-> Order
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        protected PharmacyDbContext() { }

        public DbSet<SystemAdmin> SystemAdmins { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Pharmacy> Pharmacies { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Pharmacist>  pharmacists { get; set; }
        public DbSet<Delivery>  deliveries { get; set; }
        public DbSet<Credit> Credits { get; set; }
        public DbSet<Payment> Payments { get; set; }
    }
}
