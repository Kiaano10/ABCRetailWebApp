using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Azure.Storage.Files.Shares;
using Azure;

namespace ABCRetailFunctions
{
    public class FileShareFunction
    {
        [Function("WriteToFileShare")]
        public async Task<HttpResponseData> RunAsync(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            var shareClient = new ShareClient("UseDevelopmentStorage=true", "retailfiles");
            await shareClient.CreateIfNotExistsAsync();
            var dirClient = shareClient.GetRootDirectoryClient();
            var fileClient = dirClient.GetFileClient($"Report_{Guid.NewGuid()}.txt");

            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("File share test content.")))
            {
                await fileClient.CreateAsync(stream.Length);
                await fileClient.UploadRangeAsync(new HttpRange(0, stream.Length), stream);
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("✅ File written to Azure File Share successfully.");
            return response;
        }
    }
}
