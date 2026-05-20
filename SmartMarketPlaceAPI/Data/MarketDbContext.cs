
using Microsoft.EntityFrameworkCore;
using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Data
{
    public class MarketDbContext : DbContext
    {
        public MarketDbContext(DbContextOptions<MarketDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentStatus> PaymentStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Product
            modelBuilder.Entity<Product>()
                .Property(p => p.ProductName)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductName)
                .IsUnique();

            // Category
            modelBuilder.Entity<Category>()
                .Property(c => c.CategoryName)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.CategoryName)
                .IsUnique();

            modelBuilder.Entity<OrderStatus>().HasData(
            new OrderStatus { OrderStatusId = 1, Status = "Pending" },
            new OrderStatus { OrderStatusId = 2, Status = "Processing" },
            new OrderStatus { OrderStatusId = 3, Status = "Shipped" },
            new OrderStatus { OrderStatusId = 4, Status = "Delivered" },
            new OrderStatus { OrderStatusId = 5, Status = "Cancelled" }
            );

            // Payment Status Seeding
            modelBuilder.Entity<PaymentStatus>().HasData(
                new PaymentStatus { Id = 1, Status = "Paid" },
                new PaymentStatus { Id = 2, Status = "Not Paid" }
                );


            modelBuilder.Entity<Order>()
            .HasOne(o => o.UserAddress)
            .WithMany()
            .HasForeignKey(o => o.UserAddressId)
            .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalPriceinUSD)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(o => o.UnitPriceInUsd)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(o => o.TotalPriceInUsd)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CartItem>()
                .Property(c => c.UnitPrice)
                .HasPrecision(18, 2);
        }
    }

}
