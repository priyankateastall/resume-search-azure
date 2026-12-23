using Azure.Search.Documents;
using ResumeApi.Models;

namespace ResumeApi.Services
{
    public class AzureResumeIndexSearch : IResumeIndexSearch
    {
        private SearchClient _searchClient;
        public AzureResumeIndexSearch(SearchClient searchClient)
        {
            _searchClient = searchClient;
        }
        public async Task<IReadOnlyList<string>> SearchAsync(string query, int maximumnoreturn, CancellationToken cancellationToken)
        {
            var options = new SearchOptions { Size = maximumnoreturn };
            options.Select.Add("Id");

            var response = await _searchClient.SearchAsync<ResumeSearchHit>(query, options, cancellationToken);

            var keys = new List<string>();

            await foreach (var key in response.Value.GetResultsAsync())
            {
                keys.Add(key.Document.Id);
            }

            return keys;
        }
    }
}
