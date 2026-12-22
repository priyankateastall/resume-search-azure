namespace ResumeApi.Options
{
    public class StorageOptions
    {
        public const string SectionName = "Storage";
        public string AccountUrl { get; set; } = string.Empty;
        public string ContainerName { get; set; } = "resumes";
    }
}
