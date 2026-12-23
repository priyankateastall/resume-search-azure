using System;
using System.Collections.Generic;
using System.Text;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Microsoft.Extensions.Configuration;
using ResumeFunctions.Models;

namespace ResumeFunctions.Service
{
    public class ResumeSearchService
    {

        private readonly SearchIndexClient _indexClient;
        private readonly SearchClient _searchClient;

        private readonly string _indexName;
        public ResumeSearchService(SearchIndexClient searchIndexClient, SearchClient  searchClient, IConfiguration configuration)
        {
            _searchClient = searchClient;
            _indexClient = searchIndexClient;
            _indexName = configuration["Search: IndexName"] ?? "resumes-index";
        }       

        public async Task EnsureIndexAsync(CancellationToken cancellationToken = default)
        {
            var fields = new FieldBuilder().Build(typeof(ResumeSearchDocument));
            var index = new SearchIndex(_indexName, fields);
            await _indexClient.CreateOrUpdateIndexAsync(index, cancellationToken: cancellationToken);           
        }

        public async Task UpsertAsync(string id, string candidateName, string contemt, IEnumerable<string> skills, CancellationToken cancellationToken = default)
        {
            var document = new ResumeSearchDocument
            {
                CandidateName = candidateName,
                Content = contemt,
                Id = id,
                skills = skills.ToList()
            };
            await _searchClient.MergeOrUploadDocumentsAsync(new[] { document }, cancellationToken: cancellationToken);
        }
    }
}
