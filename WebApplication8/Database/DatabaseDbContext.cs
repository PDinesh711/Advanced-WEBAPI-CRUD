using Microsoft.EntityFrameworkCore;
using WebApplication8.Model;

namespace WebApplication8.Database
{
    public class DatabaseDbContext   :DbContext
    {
        public DatabaseDbContext(DbContextOptions options):base(options)
        {
            
        }

        // Dbset 

        public DbSet<Employee> Employees { get; set; }
    }
}
