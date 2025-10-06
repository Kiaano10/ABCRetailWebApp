using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace ABCRetailWebApp.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(string connectionString, string containerName)
        {
            _containerClient = new BlobContainerClient(connectionString, containerName);
            _containerClient.CreateIfNotExists();
        }

        public async Task UploadAsync(IFormFile file)
        {
            var blobClient = _containerClient.GetBlobClient(file.FileName);
            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);
        }

        public List<string> ListBlobs()
        {
            return _containerClient.GetBlobs().Select(b => b.Name).ToList();
        }
    }
}
