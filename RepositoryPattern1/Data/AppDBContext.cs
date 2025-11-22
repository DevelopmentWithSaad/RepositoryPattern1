using Microsoft.EntityFrameworkCore;
using RepositoryPattern1.Models;

namespace RepositoryPattern1.Data
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> dbContextOptions):base(dbContextOptions)
        {
                
        }

        public DbSet<Category> Categories { get; set; }
        
        public DbSet<Product> Products { get; set; }

    }
}
