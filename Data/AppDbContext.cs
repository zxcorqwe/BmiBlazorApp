using BmiBlazorApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BmiBlazorApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();
}
