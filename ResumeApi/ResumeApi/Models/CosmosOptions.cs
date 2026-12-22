namespace ResumeApi.Models
{
    public class CosmosOptions
    {
        public const string SectionName = "Cosmos";
        public string Endpoint { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = "resumes";
        public string ContainerName { get; set; } = "candidates";
    }
}
