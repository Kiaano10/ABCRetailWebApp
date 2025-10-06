using ABCRetailWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailWebApp.Controllers
{
    public class QueueController : Controller
    {
        private readonly QueueStorageService _queueService;

        public QueueController(IConfiguration config)
        {
            _queueService = new QueueStorageService(config.GetConnectionString("AzureStorage"), "orderprocessingqueue");
        }

        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Send(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
                await _queueService.SendMessageAsync(message);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ProcessQueue()
        {
            var messages = await _queueService.ReceiveMessagesAsync();
            return View(messages);
        }

        [HttpGet]
        public async Task<IActionResult> ViewMessages()
        {
            var messages = await _queueService.ReceiveMessagesAsync();
            return View("Index", messages); // Reuse same view
        }
    }


}
