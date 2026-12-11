using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public new DbSet<Users> Users { get; set; }
    public DbSet<Cities> Cities { get; set; }
    public DbSet<Categories> Categories { get; set; }
    public DbSet<Advertisements> Advertisements { get; set; }
    public DbSet<Favorites> Favorites { get; set; }
    public DbSet<Search> Search { get; set; }
    public DbSet<EmailMessage> Emails { get; set; }
    public DbSet<Report> Reports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Users>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Cities>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<Categories>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<Favorites>()
            .HasIndex(f => new { f.UserId, f.AdvertisementId })
            .IsUnique();

        modelBuilder.Entity<Advertisements>()
            .Property(a => a.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Advertisements>(x => x.Property(a => a.CreatedAt).HasDefaultValueSql("now()"));

        modelBuilder.Entity<Search>(x => x.Property(s => s.CreatedAt).HasDefaultValueSql("now()"));

        modelBuilder.Entity<Users>()
            .HasOne(u => u.City)
            .WithMany(c => c.Users)
            .HasForeignKey(u => u.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Advertisements>()
            .HasOne(a => a.User)
            .WithMany(u => u.Advertisements)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Advertisements>()
            .HasOne(a => a.Category)
            .WithMany(c => c.Advertisements)
            .HasForeignKey(a => a.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Advertisements>()
            .HasOne(a => a.City)
            .WithMany(c => c.Advertisements)
            .HasForeignKey(a => a.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Favorites>()
            .HasOne(f => f.User)
            .WithMany(u => u.Favorites)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Favorites>()
            .HasOne(f => f.Advertisement)
            .WithMany(a => a.Favorites)
            .HasForeignKey(f => f.AdvertisementId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Search>()
            .HasOne(s => s.User)
            .WithMany(u => u.Searches)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}