using Microsoft.EntityFrameworkCore;
using OdataTest.Data.Entities;

namespace OdataTest.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
