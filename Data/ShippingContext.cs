using System;
using Microsoft.EntityFrameworkCore;
using ShippingService.Model;

namespace ShippingService.Data
{
    public class ShippingContext : DbContext
    {
        public ShippingContext(DbContextOptions<ShippingContext> options)
            : base(options)
        {
        }

        public DbSet<Shipping> Shippings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Shipping>()
                .ToTable("Shipping")
                .HasKey(s => s.ShippingId);

            modelBuilder.Entity<Shipping>()
                .Property(s => s.ShippingId)
                .HasColumnName("shipping_id");

            modelBuilder.Entity<Shipping>()
                .Property(s => s.OrderId)
                .HasColumnName("order_id");

            modelBuilder.Entity<Shipping>()
                .Property(s => s.ShippingAddress)
                .HasColumnName("shipping_address")
                .HasMaxLength(255)
                .IsRequired();

            modelBuilder.Entity<Shipping>()
                .Property(s => s.ShippingDate)
                .HasColumnName("shipping_date");

            modelBuilder.Entity<Shipping>()
                .Property(s => s.DeliveryDate)
                .HasColumnName("delivery_date");

            modelBuilder.Entity<Shipping>()
                .Property(s => s.Carrier)
                .HasColumnName("carrier")
                .HasMaxLength(100);

            modelBuilder.Entity<Shipping>()
                .Property(s => s.TrackingNumber)
                .HasColumnName("tracking_number")
                .HasMaxLength(100);

            modelBuilder.Entity<Shipping>()
                .Property(s => s.Status)
                .HasColumnName("status")
                .HasConversion(
                    v => v.ToString(),
                    v => (ShippingStatus)Enum.Parse(typeof(ShippingStatus), v))
                .IsRequired();
        }
    }
}

