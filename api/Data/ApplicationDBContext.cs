using System;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Stock> Stocks{get; set;}
    public DbSet<Comment> Comments{get; set;}
    public DbSet<Portfolio> Portfolios{get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Portfolio>(x => x.HasKey(p => new {p.AppUserId, p.StockId}));

        modelBuilder.Entity<Portfolio>().HasOne(portfolio => portfolio.AppUser).WithMany(appUser => appUser.Portfolios).HasForeignKey(portfolio => portfolio.AppUserId);
        modelBuilder.Entity<Portfolio>().HasOne(portfolio => portfolio.Stock).WithMany(stock => stock.Portfolios).HasForeignKey(portfolio => portfolio.StockId);

        // Configure all DateTime properties to use UTC
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                {
                    property.SetColumnType("timestamp with time zone");
                }
            }
        }

        List<IdentityRole> roles = new List<IdentityRole>
        {
            new IdentityRole
            {
                Id = "1",
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "1"
            },
            new IdentityRole
            {
                Id = "2",
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = "2"
            }
        };
        modelBuilder.Entity<IdentityRole>().HasData(roles);
    }
}
