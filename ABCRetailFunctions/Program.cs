using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Microsoft.Extensions.Configuration;
using ABCRetailWebApp.Services;
using Microsoft.Azure.Functions.Worker.Builder;

var builder = FunctionsApplication.CreateBuilder(args);

// Register your Azure Storage services
builder.Services.AddSingleton(x =>
    new TableStorageService(builder.Configuration["AzureWebJobsStorage"], "CustomerProfiles"));
builder.Services.AddSingleton(x =>
    new TableStorageService(builder.Configuration["AzureWebJobsStorage"], "ProductInfo"));
builder.Services.AddSingleton(x =>
    new BlobStorageService(builder.Configuration["AzureWebJobsStorage"], "product-images"));
builder.Services.AddSingleton(x =>
    new QueueStorageService(builder.Configuration["AzureWebJobsStorage"], "orderprocessingqueue"));
builder.Services.AddSingleton(x =>
    new FileStorageService(builder.Configuration["AzureWebJobsStorage"], "contracts"));

// ✅ Important line — required for .NET 8 isolated + ASP.NET Core integration
builder.ConfigureFunctionsWebApplication();

// Build and run
var app = builder.Build();
app.Run();

