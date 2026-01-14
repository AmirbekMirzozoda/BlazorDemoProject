using BlazorDemoProject.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorDemoProject.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
}