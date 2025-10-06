using ABCRetailWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailWebApp.Controllers
{
    public class FileController : Controller
    {
        private readonly FileStorageService _fileService;

        // Inject the FileStorageService via DI
        public FileController(FileStorageService fileService)
        {
            _fileService = fileService;
        }

        public IActionResult Index()
        {
            var files = _fileService.GetAllFiles(); // Correct method to list files
            return View(files);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null)
                await _fileService.UploadFileAsync(file); // Correct upload method

            return RedirectToAction("Index");
        }
    }
}
