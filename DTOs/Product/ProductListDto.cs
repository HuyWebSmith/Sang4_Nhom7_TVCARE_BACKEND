namespace TVCARE_BACKEND.DTOs.Product
{
    public class ProductListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Image { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal MinPrice { get; set; }
        public int Stock { get; set; }
    }
}
