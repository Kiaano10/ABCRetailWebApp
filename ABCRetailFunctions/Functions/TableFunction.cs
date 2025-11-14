using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Azure.Data.Tables;

namespace ABCRetailFunctions
{
    public class TableFunction
    {
        [Function("StoreToTable")]
        public async Task<HttpResponseData> RunAsync(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            var tableClient = new TableClient("UseDevelopmentStorage=true", "SalesData");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity("RetailDept", Guid.NewGuid().ToString())
            {
                { "Product", "Laptop" },
                { "Price", 1500 },
                { "Quantity", 3 }
            };

            await tableClient.AddEntityAsync(entity);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("✅ Data stored in Azure Table successfully.");
            return response;
        }
    }
}

