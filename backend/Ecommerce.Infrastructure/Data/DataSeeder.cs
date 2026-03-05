using BCrypt.Net;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public class DataSeeder
{
    private readonly AppDbContext _context;

    public DataSeeder(AppDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        await SeedAdminAsync();
        await SeedCategoriesAndProductsAsync();
    }

    private async Task SeedAdminAsync()
    {
        var adminEmail = "admin@ecommerce.com";
        var admin = await _context.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);

        if (admin is not null)
            return;

        await _context.Users.AddAsync(new User
        {
            FirstName = "Admin",
            LastName = "User",
            Email = adminEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!", workFactor: 12),
            Role = "Admin"
        });

        await _context.SaveChangesAsync();
    }

    private async Task SeedCategoriesAndProductsAsync()
    {
        if (!await _context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Elektronik", Description = "Telefon, bilgisayar ve aksesuarlar" },
                new() { Name = "Giyim", Description = "Kadın, erkek ve çocuk giyim ürünleri" },
                new() { Name = "Kitap", Description = "Kurgu, kişisel gelişim ve eğitim kitapları" },
                new() { Name = "Ev & Yaşam", Description = "Ev dekorasyonu ve yaşam ürünleri" }
            };

            await _context.Categories.AddRangeAsync(categories);
            await _context.SaveChangesAsync();
        }

        if (await _context.Products.AnyAsync())
            return;

        var categoryMap = await _context.Categories
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Name, c => c.Id);

        var products = new List<Product>
        {
            new() { Name = "Kablosuz Kulaklık", Description = "Aktif gürültü engelleme", Price = 2499.90m, Stock = 50, ImageUrl = null, CategoryId = categoryMap["Elektronik"] },
            new() { Name = "Mekanik Klavye", Description = "RGB aydınlatmalı, mavi switch", Price = 1899.00m, Stock = 30, ImageUrl = null, CategoryId = categoryMap["Elektronik"] },
            new() { Name = "4K Monitör 27\"", Description = "IPS panel, 144Hz", Price = 11499.00m, Stock = 15, ImageUrl = null, CategoryId = categoryMap["Elektronik"] },
            new() { Name = "Basic Tişört", Description = "%100 pamuk", Price = 349.90m, Stock = 120, ImageUrl = null, CategoryId = categoryMap["Giyim"] },
            new() { Name = "Slim Fit Jean", Description = "Esnek kumaş", Price = 899.90m, Stock = 80, ImageUrl = null, CategoryId = categoryMap["Giyim"] },
            new() { Name = "Kapüşonlu Sweatshirt", Description = "Unisex model", Price = 1099.00m, Stock = 60, ImageUrl = null, CategoryId = categoryMap["Giyim"] },
            new() { Name = "Temiz Kod", Description = "Yazılım ustalığı el kitabı", Price = 599.00m, Stock = 40, ImageUrl = null, CategoryId = categoryMap["Kitap"] },
            new() { Name = "Mikroservis Mimarisi", Description = "Pratik rehber", Price = 729.50m, Stock = 35, ImageUrl = null, CategoryId = categoryMap["Kitap"] },
            new() { Name = "Alışkanlıkların Gücü", Description = "Kişisel gelişim", Price = 279.90m, Stock = 90, ImageUrl = null, CategoryId = categoryMap["Kitap"] },
            new() { Name = "Ortopedik Yastık", Description = "Boyun destekli visco", Price = 649.90m, Stock = 70, ImageUrl = null, CategoryId = categoryMap["Ev & Yaşam"] },
            new() { Name = "Seramik Kahve Kupası", Description = "350ml, 2'li set", Price = 229.00m, Stock = 150, ImageUrl = null, CategoryId = categoryMap["Ev & Yaşam"] },
            new() { Name = "Masa Lambası", Description = "Dokunmatik, 3 kademe ışık", Price = 799.00m, Stock = 55, ImageUrl = null, CategoryId = categoryMap["Ev & Yaşam"] }
        };

        await _context.Products.AddRangeAsync(products);
        await _context.SaveChangesAsync();
    }
}