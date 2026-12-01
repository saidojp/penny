using Microsoft.EntityFrameworkCore;

namespace penny.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){    }

    public DbSet<penny.Models.Expense> Expenses { get; set; }
    
}
