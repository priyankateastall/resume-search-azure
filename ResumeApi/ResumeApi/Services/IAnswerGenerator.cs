using ResumeApi.Models;

namespace ResumeApi.Services
{
    public interface IAnswerGenerator
    {
        Task<string> GenerateAnswerAsync(string question, IReadOnlyList<ResumeExcerpt> excerpts, CancellationToken cancellationToken = default);
    }
}
