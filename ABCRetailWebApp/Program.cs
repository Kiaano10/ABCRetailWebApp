using ABCRetailWebApp.Models;
using ABCRetailWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

string azureConnection = builder.Configuration.GetConnectionString("AzureStorage");

// Register services with DI
builder.Services.AddSingleton(x => new TableStorageService(azureConnection, "CustomerProfiles"));
builder.Services.AddSingleton(x => new TableStorageService(azureConnection, "ProductInfo"));
builder.Services.AddSingleton(x => new BlobStorageService(azureConnection, "product-images"));
builder.Services.AddSingleton(x => new QueueStorageService(azureConnection, "orderprocessingqueue"));
builder.Services.AddSingleton(x => new FileStorageService(azureConnection, "contracts"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
