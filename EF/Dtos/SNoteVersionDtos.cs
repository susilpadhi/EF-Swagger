namespace EF.Dtos
{
    public class SNoteVersionReadDto
    {
        public Guid ID { get; set; }
        public int Version { get; set; }
        public string? Name { get; set; }
        public bool IsValid { get; set; }
        public bool IsValidVersion { get; set; }
    }

    public class SNoteVersionDto
    {
        public Guid? ID { get; set; } // Nullable for create, required for update
        public int Version { get; set; }
        public string? Name { get; set; }
        public bool IsValid { get; set; }
        public bool IsValidVersion { get; set; }
    }
}