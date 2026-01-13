using MINI64_BACKEND.models;

namespace TVCARE_BACKEND.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string? ImageUrl { get; set; }
        public bool IsMain { get; set; } // ảnh đại diện
    }
}
