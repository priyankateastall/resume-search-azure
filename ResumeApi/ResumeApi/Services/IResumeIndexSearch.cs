namespace ResumeApi.Services
{
    public interface IResumeIndexSearch
    {
        Task<IReadOnlyList<string>> SearchAsync(string query, int maximumnoreturn, CancellationToken cancellationToken);
    }
}
