using Microsoft.AspNetCore.Routing.Matching;
using ResumeApi.Models;

namespace ResumeApi.Services
{
    public class CandidateSearchService : ICandidateSearchService
    {
        private readonly IResumeIndexSearch _index;
        private readonly ICandidateRepository _repository;
        public CandidateSearchService(IResumeIndexSearch index, ICandidateRepository  repository)
        {
             _index = index;
            _repository = repository;
            
        }
        public async Task<IReadOnlyList<Candidate>> SearchAsync(string query, int top, CancellationToken cancellationToken = default)
        {
            var keys = await _index.SearchAsync(query, top, cancellationToken);
            var candidates = new List<Candidate>();
            foreach (var key in keys) 
            {
               var candidate = await _repository.GetIdByAsync(key, cancellationToken);
                if (candidate is not null)
                {
                    candidates.Add(candidate);
                }
            }
            return candidates;
        }
    }
}
