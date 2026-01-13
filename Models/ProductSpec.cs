using MINI64_BACKEND.models;

namespace TVCARE_BACKEND.Models
{
    public class ProductSpec
    {

        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int SpecId { get; set; }
        public Spec Spec { get; set; }

        public string Value { get; set; }
    }
}
