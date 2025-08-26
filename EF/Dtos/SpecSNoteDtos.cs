namespace EF.Dtos
{
    public class SpecSNoteReadDto
    {
        public Guid ID { get; set; }
        public Guid SpecificationID { get; set; }
        public Guid SNoteVersionID { get; set; }
        public string? CAUnitID { get; set; }
        public bool IsValid { get; set; }
        public bool IsValidVersion { get; set; }
    }

    public class SpecSNoteDto
    {
        public Guid? ID { get; set; } // Nullable for create, required for update
        public Guid SpecificationID { get; set; }
        public Guid SNoteVersionID { get; set; }
        public string? CAUnitID { get; set; }
        public bool IsValid { get; set; }
        public bool IsValidVersion { get; set; }
    }
}