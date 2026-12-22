using ResumeApi.Models;

namespace ResumeApi.Services
{
    public interface IResumeStorage
    {
        Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);
        Task<ResumeFile?> GetAsync(string key, CancellationToken cancellationToken= default);
    }
}
