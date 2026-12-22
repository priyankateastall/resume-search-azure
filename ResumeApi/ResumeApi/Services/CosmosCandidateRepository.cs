using System.Net;
using Microsoft.Azure.Cosmos;
using ResumeApi.Models;



namespace ResumeApi.Services
{
    public class CosmosCandidateRepository : ICandidateRepository
    {
        private readonly Container _container;
        public CosmosCandidateRepository(Container container)
        {
            _container = container;
        }
        public async Task CreatAsync(Candidate candidate, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(candidate.Id))
            {
                throw new ArgumentException("Candidate must have an Id.", nameof(candidate));
            }
            await _container.CreateItemAsync(candidate, new PartitionKey(candidate.Id), cancellationToken: cancellationToken);

        }

        public async Task<Candidate?> GetIdByAsync(string id, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _container.ReadItemAsync<Candidate>(id, new PartitionKey(id), cancellationToken: cancellationToken);
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<IReadOnlyList<Candidate?>> GetSkillsByAsync(string skills, CancellationToken cancellationToken = default)
        {
            var query = new QueryDefinition("Select * from c WHERE ARRAY_CONTAINS(c.skills, @skill)").WithParameter("@skill",skills);
            var results = new List<Candidate>();
            using var _iterator = _container.GetItemQueryIterator<Candidate>(query);   

            while (_iterator.HasMoreResults)
            {
                var page = await _iterator.ReadNextAsync(cancellationToken);
                results.AddRange(page);
            }
            return results;
        }
    }
}
