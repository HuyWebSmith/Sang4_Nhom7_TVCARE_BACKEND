namespace TVCARE_BACKEND.DTOs.Product
{
    public class UpdateProductVariantDto
    {
        public string VariantName { get; set; } = null!;
        public int Size { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
