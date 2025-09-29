using Microsoft.EntityFrameworkCore;

namespace HealthTrackAPI.Data
{
    // usa el DbContext de EF Core explícitamente para evitar ambigüedades
    public sealed class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Deja los DbSet<> para después, así compila seguro.
        // public DbSet<User> Users { get; set; }
        // ...
    }
}