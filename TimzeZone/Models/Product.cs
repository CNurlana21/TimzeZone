namespace TimzeZone.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public Category Category { get; set; }
        public int CategoryId { get; set; }
        public DateTime CreateDate { get; set; }
        public ICollection<ProductImage> ProductImages { get; set; }
    }
}
