using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Azure.Storage.Queues;

namespace ABCRetailFunctions
{
    public class QueueFunction
    {
        [Function("WriteToQueue")]
        public async Task<HttpResponseData> RunAsync(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            var queueClient = new QueueClient("UseDevelopmentStorage=true", "transactionqueue");
            await queueClient.CreateIfNotExistsAsync();
            await queueClient.SendMessageAsync("New transaction added.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("✅ Message written to Queue successfully.");
            return response;
        }
    }
}
