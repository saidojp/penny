using Microsoft.EntityFrameworkCore;

namespace penny.Data;

public class AppContext : DbContext
{
    public AppContext(DbContextOptions<AppContext> options) : base(options)
    {
        
    }
}
