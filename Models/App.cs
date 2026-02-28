namespace Repository.Models
{
    public class App
    {
        public Guid Id { get; set; }= Guid.NewGuid();
        public string Name { get; set; }=string.Empty;
        public DateTime CreationTime { get; set; }=DateTime.UtcNow;
        public string Category { get; set; }=string.Empty;
        public double? Size { get; set; }
        public int? LicenseStartYear { get; set; }
        public int? LicenseEndYear { get; set; }
        public string Description { get; set; }= string.Empty;
    }
}
