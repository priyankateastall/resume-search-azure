using ResumeApi.Models;

namespace ResumeApi.Services
{
    public interface IResumeAnswerService
    {
        Task<AskResponse> ResumeAnswerAsync(string question, CancellationToken cancellationToken = default);
    }
}
