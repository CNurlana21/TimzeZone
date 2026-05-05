using Microsoft.EntityFrameworkCore;
using TimzeZone.Models;

namespace TimzeZone.Dal
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categorys { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
    }
    
}
