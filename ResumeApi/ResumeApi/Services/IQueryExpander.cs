namespace ResumeApi.Services
{
    public interface IQueryExpander
    {
        Task<string> ExpandAsync(string question, CancellationToken cancellationToken = default);
    }
}
