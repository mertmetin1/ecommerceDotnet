using ECommerce.Domain.Entities;      // Domain katmanındaki entity sınıfları (User, Product, Order vb.)
using ECommerce.Domain.Enums;         // Enum tipleri (bu dosyada direkt kullanılmasa da projede kullanılabilir)
using Microsoft.EntityFrameworkCore;  // EF Core ana namespace'i (DbContext, DbSet, ModelBuilder vb.)

namespace ECommerce.Infrastructure.Data; // Infrastructure katmanındaki Data namespace'i

// Uygulamanın veritabanı ile iletişim kurduğu ana EF Core context sınıfı
public class AppDbContext : DbContext
{
    // DI container'dan gelen DbContext ayarlarını base DbContext'e iletir
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Users tablosuna karşılık gelen koleksiyon
    public DbSet<User> Users => Set<User>();

    // Products tablosuna karşılık gelen koleksiyon
    public DbSet<Product> Products => Set<Product>();

    // Categories tablosuna karşılık gelen koleksiyon
    public DbSet<Category> Categories => Set<Category>();

    // Carts tablosuna karşılık gelen koleksiyon
    public DbSet<Cart> Carts => Set<Cart>();

    // CartItems tablosuna karşılık gelen koleksiyon
    public DbSet<CartItem> CartItems => Set<CartItem>();

    // Orders tablosuna karşılık gelen koleksiyon
    public DbSet<Order> Orders => Set<Order>();

    // OrderItems tablosuna karşılık gelen koleksiyon
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // Entity'lerin veritabanındaki mapping/config ayarlarının yapıldığı yer
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User entity'sinde Email alanına unique index koyar (aynı email tekrar edemez)
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Katalog sorgulari icin temel indexler
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Name);

        modelBuilder.Entity<Product>()
            .HasIndex(p => new { p.CategoryId, p.Price });

        modelBuilder.Entity<Order>()
            .HasIndex(o => new { o.UserId, o.CreatedAt });

        modelBuilder.Entity<OrderItem>()
            .HasIndex(oi => oi.OrderId);

        modelBuilder.Entity<CartItem>()
            .HasIndex(ci => new { ci.CartId, ci.ProductId })
            .IsUnique();

        // Product.Price alanını decimal(18,2) hassasiyetinde tutar
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        // OrderItem.UnitPrice alanını decimal(18,2) hassasiyetinde tutar
        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasPrecision(18, 2);

        // Order.TotalAmount alanını decimal(18,2) hassasiyetinde tutar
        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        // Order.Status enum alanını veritabanında int yerine string olarak saklar
        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<string>();
    }
}