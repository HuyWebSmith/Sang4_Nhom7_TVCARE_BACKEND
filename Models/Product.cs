using TVCARE_BACKEND.Models;

namespace MINI64_BACKEND.models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public string? Image { get; set; }
        public string? Description { get; set; }

 
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
       
        public ICollection<ProductImage>? Images { get; set; }
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
