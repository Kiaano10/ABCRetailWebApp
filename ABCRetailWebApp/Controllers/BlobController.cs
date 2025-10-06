using ABCRetailWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailWebApp.Controllers
{
    public class BlobController : Controller
    {
        private readonly BlobStorageService _blobService;

        public BlobController(IConfiguration config)
        {
            _blobService = new BlobStorageService(config.GetConnectionString("AzureStorage"), "product-images");
        }

        public IActionResult Index()
        {
            var blobs = _blobService.ListBlobs();
            return View(blobs);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null)
                await _blobService.UploadAsync(file);
            return RedirectToAction("Index");
        }
    }
}
