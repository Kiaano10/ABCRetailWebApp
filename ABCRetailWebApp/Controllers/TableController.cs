using ABCRetailWebApp.Models;
using ABCRetailWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailWebApp.Controllers
{
    public class TableController : Controller
    {
        private readonly TableStorageService _customerTable;
        private readonly TableStorageService _productTable;
        private readonly QueueStorageService _queueService;

        public TableController(IConfiguration config)
        {
            var conn = config.GetConnectionString("AzureStorage");
            _customerTable = new TableStorageService(conn, "CustomerProfiles");
            _productTable = new TableStorageService(conn, "ProductInfo");
            _queueService = new QueueStorageService(conn, "orderprocessingqueue");
        }

        public IActionResult Index()
        {
            var customers = _customerTable.GetAllEntities<CustomerProfileEntity>();
            var products = _productTable.GetAllEntities<ProductEntity>();
            ViewBag.Products = products;
            return View(customers);
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer(CustomerProfileEntity entity)
        {
            await _customerTable.AddEntityAsync(entity);
            await _queueService.SendMessageAsync($"New customer added: {entity.Name}");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(ProductEntity entity)
        {
            await _productTable.AddEntityAsync(entity);
            await _queueService.SendMessageAsync($"New product added: {entity.ProductName}");
            return RedirectToAction("Index");
        }
    }
}
