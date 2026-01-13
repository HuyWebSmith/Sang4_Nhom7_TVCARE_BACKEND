using MINI64_BACKEND.models;

namespace TVCARE_BACKEND.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string? CategoryName { get; set; }

        // Navigation
        public ICollection<Product>? Products { get; set; }
    }
}
