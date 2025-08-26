using System.ComponentModel.DataAnnotations;

namespace EF.Entities
{
    public class SNoteVersion
    {
        [Key]
        public Guid ID { get; set; }
        public int Version { get; set; }
        public string? Name { get; set; }
        public bool IsValid { get; set; }
        public bool IsValidVersion { get; set; }
    }
}