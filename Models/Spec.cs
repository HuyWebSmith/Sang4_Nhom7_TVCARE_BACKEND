using TVCARE_BACKEND.enums;

namespace TVCARE_BACKEND.Models
{
    public class Spec
    {
        public int Id { get; set; }

        public string Name { get; set; }       
        public string? Unit { get; set; }     

        public SpecValueType ValueType { get; set; }

        public string? OptionsJson { get; set; }
        // ["HDR10", "HDR10+", "Dolby Vision"]

        public bool IsFilterable { get; set; }
        public bool IsRequired { get; set; }   

        public int SortOrder { get; set; }    
    }
}
