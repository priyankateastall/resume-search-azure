namespace ResumeApi.Models
{
    public record ResumeFile(Stream Content, string ContentType, string FileName);

}