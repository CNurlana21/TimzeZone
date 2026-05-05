using Microsoft.EntityFrameworkCore;

namespace TimzeZone.Models.ViewModels
{
    public class HomeVM
    {
        public List<Product> Prducts { get; set; }
        public DbSet<Category> Categorys { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
    }
}
