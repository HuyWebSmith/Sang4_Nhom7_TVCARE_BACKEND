namespace TVCARE_BACKEND.DTOs.Product
{
    public class CreateProductDto
    {
        public string Name { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string? Description { get; set; }


        public int? CategoryId { get; set; }

      

        public List<CreateProductVariantDto> Variants { get; set; } = new();
    }
}
