using Microsoft.EntityFrameworkCore;
using ValeraApi.Models;

namespace ValeraApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Valera> Valeras => Set<Valera>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(user => user.Email).IsRequired().HasMaxLength(256);
            entity.Property(user => user.Username).IsRequired().HasMaxLength(80);
            entity.Property(user => user.PasswordHash).IsRequired();
            entity.Property(user => user.Role).IsRequired();
            entity.HasIndex(user => user.Email).IsUnique();
        });

        modelBuilder.Entity<Valera>(entity =>
        {
            entity.Property(valera => valera.Name).IsRequired().HasMaxLength(100);
            entity.HasOne(valera => valera.OwnerUser)
                .WithMany(user => user.Valeras)
                .HasForeignKey(valera => valera.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
