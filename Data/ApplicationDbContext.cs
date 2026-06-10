using Microsoft.EntityFrameworkCore;
using ProductStoreMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ProductStoreMVC.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public DbSet<CartItem> CartItems { get; set; }
}