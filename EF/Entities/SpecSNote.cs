using System.ComponentModel.DataAnnotations;

namespace EF.Entities
{
    public class SpecSNote
    {
        [Key]
        public Guid ID { get; set; }
        public Guid SpecificationID { get; set; }
        public Guid SNoteVersionID { get; set; }
        public string? CAUnitID { get; set; }
        public bool IsValid { get; set; }
        public bool IsValidVersion { get; set; }
    }
}