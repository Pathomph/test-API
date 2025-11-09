using Microsoft.EntityFrameworkCore;
using WebAPI_Test.Models;

namespace WebAPI_Test.Data
{
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

            public DbSet<Product> Products { get; set; }
            public DbSet<Category> Categories { get; set; }
        }
    
}
