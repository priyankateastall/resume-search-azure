using ResumeApi.Models;

namespace ResumeApi.Services
{
    public interface ICandidateSearchService
    {        Task<IReadOnlyList<Candidate>> SearchAsync(string query, int top, CancellationToken cancellationToken = default);
    }
}
