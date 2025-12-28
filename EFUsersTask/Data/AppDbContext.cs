using EFUsersTask.Models;
using Microsoft.EntityFrameworkCore;

namespace EFUsersTask.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EFUsersDb;Trusted_Connection=True;TrustServerCertificate=True"
            );
        }
    }
}
