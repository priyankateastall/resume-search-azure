using System.Collections.Specialized;
using ResumeApi.Models;

namespace ResumeApi.Services
{
    public interface ICandidateRepository
    {
        Task CreatAsync(Candidate candidate, CancellationToken cancellationToken = default);
        Task<Candidate?> GetIdByAsync(string id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Candidate?>> GetSkillsByAsync(string skills, CancellationToken cancellationToken = default);
    }
}
