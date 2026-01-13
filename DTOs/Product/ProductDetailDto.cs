namespace TVCARE_BACKEND.DTOs.Product
{
    public class ProductDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string? Description { get; set; }

        public string BrandName { get; set; } = null!;
        public string? CategoryName { get; set; }

  

        public List<ProductVariantDto> Variants { get; set; } = new();
    }
}
