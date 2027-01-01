namespace ResumeApi.Models
{

    public record AskResponse(string Answer, IReadOnlyList<string> Sources);

}
