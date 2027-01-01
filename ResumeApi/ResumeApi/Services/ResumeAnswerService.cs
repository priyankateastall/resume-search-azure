using System.Reflection.Emit;
using Microsoft.Identity.Client.Extensions.Msal;
using ResumeApi.Models;

namespace ResumeApi.Services
{
    public class ResumeAnswerService : IResumeAnswerService
    {
        private const int TopResumes = 5;
        private const int MaxCharsPerResume = 4000;

        private readonly ICandidateSearchService _candidateSearchService;
        private readonly IResumeStorage _resumeStorage;
        private readonly IAnswerGenerator _answerGenerator;
        private readonly IQueryExpander _queryExpander;
        public ResumeAnswerService(ICandidateSearchService candidateSearchService, IResumeStorage resumeStorage, IAnswerGenerator answerGenerator, IQueryExpander queryExpander)
        {
            _candidateSearchService = candidateSearchService;
            _resumeStorage = resumeStorage;
            _answerGenerator = answerGenerator;
            _queryExpander = queryExpander;
        }

        public async Task<AskResponse> ResumeAnswerAsync(string question, CancellationToken cancellationToken = default)
        {
            //var expander = _queryExpander.ExpandAsync(question, cancellationToken: cancellationToken);
            var candidates = await _candidateSearchService.SearchAsync($"{question} {question}", TopResumes, cancellationToken);
            var excerrts = new List<ResumeExcerpt>();

            foreach (var candidate in candidates)
            {
                var file = await _resumeStorage.GetAsync(candidate.Id, cancellationToken);
                if (file is null)
                {
                    continue;
                }

                using var reader = new StreamReader(file.Content);
                var text = await reader.ReadToEndAsync(cancellationToken);

                excerrts.Add(new ResumeExcerpt(candidate.Id, candidate.CandidateName, Truncate(text)));
            }

            if (excerrts.Count == 0)
            {
                return new AskResponse("No matching resumes were found for that question.", Array.Empty<string>());
            }

            var answer = await _answerGenerator.GenerateAnswerAsync(question, excerrts, cancellationToken);
            var sources = excerrts.Select(e => e.CandidateName).Distinct().ToList();

            return new AskResponse(answer, sources);
        }

        private static string Truncate(string text) =>
            text.Length <= MaxCharsPerResume ? text : text[..MaxCharsPerResume];
    }
}
