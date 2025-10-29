using Mas.Api.Core.Interface;
using Mas.Api.Core.Models;
using Mas.Api.WebApi.Middleware;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Mas.Api.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [MachineCredential]
    public class BlobStorageController : ControllerBase
    {
        private readonly IBlobStorageService _blobStorageService;
        private readonly IMasLogger<BlobStorageController> _logger;

        public BlobStorageController(IBlobStorageService blobStorageService, IMasLogger<BlobStorageController> logger)
        {
            _blobStorageService = blobStorageService;
            _logger = logger;
        }

        [HttpPost("fileUpload")]
        public async Task<IActionResult> UploadFileToBlob([FromForm] FileUploadRequest fileUploadRequest)
        {
            _logger.LogInformation($"UploadFileToBlob - Controller action initiated from machine {fileUploadRequest.MachineName}");
            
            if (!ModelState.IsValid)
                return StatusCode(413, new { message = "PAYLOAD TOO LARGE" });

            var result = await _blobStorageService.SaveFileToBlobAsync(fileUploadRequest);

            _logger.LogInformation($"UploadFileToBlob - Controller action completed from machine {fileUploadRequest.MachineName} with status code {result.StatusCode}");
            return StatusCode(result.StatusCode.GetValueOrDefault(), new { message = result.Message });
        }
    }
}
