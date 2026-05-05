namespace TimzeZone.Models
{
    public class ProductImage
    {public int Id { get; set; }
        public int ImageUrl { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
