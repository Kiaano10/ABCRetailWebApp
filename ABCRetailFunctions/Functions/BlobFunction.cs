using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Azure.Storage.Blobs;

namespace ABCRetailFunctions
{
    public class BlobFunction
    {
        [Function("WriteToBlob")]
        public async Task<HttpResponseData> RunAsync(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            var blobServiceClient = new BlobServiceClient("UseDevelopmentStorage=true");
            var containerClient = blobServiceClient.GetBlobContainerClient("retaildata");
            await containerClient.CreateIfNotExistsAsync();

            string fileName = $"data_{Guid.NewGuid()}.txt";
            var blobClient = containerClient.GetBlobClient(fileName);

            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Hello from Blob!")))
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync($"✅ File '{fileName}' uploaded to Blob Storage.");
            return response;
        }
    }
}
