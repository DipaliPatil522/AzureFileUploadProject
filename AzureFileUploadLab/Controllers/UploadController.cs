using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;

namespace AzureFileUploadLab.Controllers
{
    public class UploadController : Controller
    {
        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
        private readonly BlobServiceClient _blobServiceClient;
        public UploadController(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxFileSize)]
        public async Task<IActionResult> Upload(IFormFile? file)
        {
            if (file is null || file.Length == 0)
            {
                ViewBag.Message = "Please select a file.";
                return View("Index");
            }
            if (file.Length > MaxFileSize)
            {
                ViewBag.Message = "The maximum file size is 10 MB.";
                return View("Index");
            }
            try
            {            
                var containerClient =
                _blobServiceClient.GetBlobContainerClient("uploads");
                // Use a generated name rather than trusting the supplied file name.
                var extension = Path.GetExtension(Path.GetFileName(file.FileName));
                var blobName = $"{Guid.NewGuid():N}{extension}";
                var blobClient = containerClient.GetBlobClient(blobName);
                await using var stream = file.OpenReadStream();
                await blobClient.UploadAsync(
                stream,
                new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        // Avoid trusting a browser-supplied content type.
                        ContentType = "application/octet-stream"

                    }
                });
                ViewBag.Message = "File uploaded successfully!";
                ViewBag.BlobName = blobName;
            }
            catch (Exception)
            {
                // Log the exception on the server in a real application.
                ViewBag.Message =
                "Upload failed. Check the application logs and Azure configuration.";
            }
                
            return View("Index");
        }

    }
}
