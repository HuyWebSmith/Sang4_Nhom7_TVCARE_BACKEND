using TVCARE_BACKEND.enums;

namespace TVCARE_BACKEND.DTOs.Product
{
    public class SpecDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Unit { get; set; }
        public SpecValueType ValueType { get; set; }
        public string? OptionsJson { get; set; }
        public bool IsFilterable { get; set; }
        public bool IsRequired { get; set; }
        public int SortOrder { get; set; }
    }
}
