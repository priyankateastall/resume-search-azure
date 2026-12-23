using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ResumeFunctions.Models;
using ResumeFunctions.Service;

namespace ResumeFunctions.Functions
{
    public class ProcessResumeFunction
    {
        private readonly ILogger _logger;
        private readonly ResumeSearchService _resumeSearchService;
        private readonly Container _container;
        public ProcessResumeFunction(CosmosClient cosmosClient, IConfiguration configuration, ResumeSearchService resumeSearchService, ILogger<ProcessResumeFunction> logger)
        {
            _container = cosmosClient.GetContainer(
                configuration["Cosmos:DatabaseName"] ?? "resumes",
            configuration["Cosmos:ContainerName"] ?? "candidates");
            _logger = logger;
            _resumeSearchService = resumeSearchService;
        }

        [Function(nameof(ProcessResumeFunction))]
        public async Task Run([BlobTrigger("resumes/{name}", Connection = "AzureWebJobsStorage")] Stream stream, string name,CancellationToken cancellationToken)
        {
            using var blobStreamReader = new StreamReader(stream);
            var text = await blobStreamReader.ReadToEndAsync(cancellationToken);
            var key = name.Split('/')[0];
            var candidateName = ReadField(text, "Name:");
            var skills = ReadField(text, "Skills:")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

            var candidate = new CandidateDocument
            {
                Id = key,
                CandidateName = candidateName,
                FileName = name,
                ContentType = "text/plain",
                Skills = skills,
                UploadedAt = DateTime.UtcNow
            };

            await _container.UpsertItemAsync(candidate ,new PartitionKey(candidate.Id), cancellationToken: cancellationToken);

            await _resumeSearchService.EnsureIndexAsync(cancellationToken);
            await _resumeSearchService.UpsertAsync(key, candidateName, text, skills, cancellationToken);

            _logger.LogInformation("Saved candidate {Id} with {SkillCount} skills.", candidate.Id, skills.Count);

            _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name, text);
        }

        private static string ReadField(string text, string prefix)
        {
            foreach (var line in text.Split('\n'))
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return trimmed[prefix.Length..].Trim();
                }
            }

            return string.Empty;
        }
    }
}
