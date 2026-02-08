using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using SneakerShop.Auth;
using SneakerShop.Entities;

namespace SneakerShop.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Size> Sizes => Set<Size>();
    public DbSet<Sneaker> Sneakers => Set<Sneaker>();
    public DbSet<SneakerCategory> SneakerCategories => Set<SneakerCategory>();
    public DbSet<SneakerSize> SneakerSizes => Set<SneakerSize>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<SneakerCategory>()
            .HasKey(x => new { x.SneakerId, x.CategoryId });

        builder.Entity<SneakerSize>()
            .HasKey(x => new { x.SneakerId, x.SizeId });

        builder.Entity<Cart>()
            .HasIndex(x => x.UserId)
            .IsUnique(); // one cart per user (nice business rule)
    }
}
