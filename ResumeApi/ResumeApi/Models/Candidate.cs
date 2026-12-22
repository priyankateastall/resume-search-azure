namespace ResumeApi.Models
{
    public class Candidate
    {
        public string Id { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new();
        public DateTime UploadedAt { get; set; }
    }
}
