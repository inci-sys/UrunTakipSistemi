using Microsoft.EntityFrameworkCore;
using UrunTakip.Models;

namespace UrunTakip.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) 
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
