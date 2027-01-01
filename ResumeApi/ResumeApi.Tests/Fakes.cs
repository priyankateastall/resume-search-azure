using System;
using System.Collections.Generic;
using System.Text;
using ResumeApi.Models;
using ResumeApi.Services;

namespace ResumeApi.Tests
{
    internal class FakeCandidateSearchService : ICandidateSearchService
    {
        public List<Candidate> Results { get; set; } = new();
        public Task<IReadOnlyList<Candidate>> SearchAsync(string query, int top, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Candidate>>(Results);
        }
    }
    internal class FakeResumeStorage : IResumeStorage
    {
        public Dictionary<string, string> Texts { get; } = new();
        public Task<ResumeFile?> GetAsync(string key, CancellationToken cancellationToken = default)
        {
            if (!Texts.TryGetValue(key, out var text))
            {
                return Task.FromResult<ResumeFile?>(null);
            }

            var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
            return Task.FromResult<ResumeFile?>(new ResumeFile(stream, "text/plain", key + ".txt"));
        }

        public Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
    internal class FakeQueryExpander : IQueryExpander
    {
        public Task<string> ExpandAsync(string question, CancellationToken cancellationToken = default) =>
            Task.FromResult(string.Empty);
    }

    internal class FakeAnswerGenerator : IAnswerGenerator
    {
        public int CallCount { get; private set; }
        public string Reply { get; set; } = "fake answer";

        public Task<string> GenerateAnswerAsync(string question, IReadOnlyList<ResumeExcerpt> excerpts, CancellationToken cancellationToken = default)
        {
            CallCount++;
            return Task.FromResult(Reply);
        }
    }
}
