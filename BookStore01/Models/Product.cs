namespace BookStore01.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ProductDetail? Detail { get; set; }

        public List<Tag> Tags { get; set; } = new List<Tag>();
    }
}
