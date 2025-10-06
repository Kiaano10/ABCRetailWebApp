using Azure.Storage.Files.Shares;
using Azure;
using Azure.Storage.Files.Shares.Models;

namespace ABCRetailWebApp.Services
{
    public class FileStorageService
    {
        private readonly ShareClient _shareClient;

        public FileStorageService(string connectionString, string shareName)
        {
            _shareClient = new ShareClient(connectionString, shareName);
            _shareClient.CreateIfNotExists();
        }

        public async Task UploadFileAsync(IFormFile file)
        {
            var directory = _shareClient.GetRootDirectoryClient();
            var fileClient = directory.GetFileClient(file.FileName);

            using (var stream = file.OpenReadStream())
            {
                await fileClient.CreateAsync(stream.Length);
                await fileClient.UploadRangeAsync(
                    new HttpRange(0, stream.Length),
                    stream
                );
            }
        }

        public List<string> GetAllFiles()
        {
            var files = new List<string>();
            var directory = _shareClient.GetRootDirectoryClient();

            foreach (ShareFileItem item in directory.GetFilesAndDirectories())
            {
                if (!item.IsDirectory)
                    files.Add(item.Name);
            }

            return files;
        }
    }
}