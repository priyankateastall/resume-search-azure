namespace ResumeApi.Options
{
    public class AzureOpenAIOptions
    {
        public const string SectionName = "AzureOpenAI";
        public string Endpoint { get; set; } = string.Empty;
        public string DeploymentName { get; set; } = string.Empty;
    }
}
