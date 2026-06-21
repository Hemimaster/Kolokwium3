using Microsoft.EntityFrameworkCore;

namespace Kolokwium3.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}