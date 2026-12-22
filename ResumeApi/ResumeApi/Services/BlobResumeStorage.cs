using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;
using ResumeApi.Models;
using ResumeApi.Options;

namespace ResumeApi.Services
{
    public class BlobResumeStorage : IResumeStorage
    {
        private readonly BlobContainerClient _blobContainerClient;
        public BlobResumeStorage(BlobContainerClient blobContainerClient)
        {
            _blobContainerClient = blobContainerClient;

        }

        public async Task<ResumeFile?> GetAsync(string key, CancellationToken cancellationToken = default)
        {
            if (!Guid.TryParse(key, out _))
            {
                return null;
            }

            var options = new GetBlobsOptions
            {
                Traits = BlobTraits.Metadata,
                Prefix = $"{key}/"
            };

            await foreach (var item in _blobContainerClient.GetBlobsAsync(options, cancellationToken: cancellationToken))               
            {
                var blob = _blobContainerClient.GetBlobClient(item.Name);
                var download = await blob.DownloadStreamingAsync(cancellationToken: cancellationToken);
                var details = download.Value.Details;

                var filename = details.Metadata.TryGetValue("filename", out var name)?  name : Path.GetFileName(item.Name);
                   
                return new ResumeFile(download.Value.Content,details.ContentType, filename);
            }
            return null;
        }

        public async Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
        {          

            var key = Guid.NewGuid().ToString();
            var safeFileName = Path.GetFileName(fileName);
            var blob = _blobContainerClient.GetBlobClient($"{key}/{safeFileName}");

            var options = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType },
                Metadata = new Dictionary<string, string> { ["filename"] = safeFileName }
            };

            await blob.UploadAsync(content, options, cancellationToken);
            return key;
        }
    }
}
