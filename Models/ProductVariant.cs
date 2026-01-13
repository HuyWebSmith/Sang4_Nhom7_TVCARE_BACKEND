using MINI64_BACKEND.models;

namespace TVCARE_BACKEND.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public string VariantName { get; set; } = null!;
        public int Size { get; set; }       
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
