namespace TVCARE_BACKEND.DTOs.Product
{
    public class UpdateProductDto
    {
        public string Name { get; set; } = null!;
        public string? Image { get; set; }
        public string? Description { get; set; }

        public int ScreenSize { get; set; }
        public string Resolution { get; set; } = null!;
        public int WarrantyMonths { get; set; }

        public List<UpdateProductVariantDto> Variants { get; set; } = new();
    }
}
