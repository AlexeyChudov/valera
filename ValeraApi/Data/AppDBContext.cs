using Microsoft.EntityFrameworkCore;
using ValeraApi.Models;

namespace ValeraApi.Data;

public class AppDbContext : DbContext
{
    public DbSet<Valera> Valeras { get; set; }
    public DbSet<AppUser> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Valera>()
            .Property(valera => valera.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.Email)
            .IsUnique();
        modelBuilder.Entity<AppUser>()
            .Property(user => user.Email)
            .HasMaxLength(256);
        modelBuilder.Entity<AppUser>()
            .Property(user => user.Username)
            .HasMaxLength(80);
        modelBuilder.Entity<RefreshToken>()
            .HasIndex(token => token.TokenHash)
            .IsUnique();
        modelBuilder.Entity<RefreshToken>()
            .Property(token => token.TokenHash)
            .HasMaxLength(64);
    }
}
