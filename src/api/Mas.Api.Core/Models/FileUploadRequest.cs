using Mas.Api.Core.Attributes;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Mas.Api.Core.Models
{
    public class FileUploadRequest
    {
        [Required]
        [MaxFileSizeAttribute(10 * 1024 * 1024)]
        public IFormFile? File { get; set; }
        [Required]
        public string? MachineName { get; set; }
        [Required]
        public DateTime? TestExecutionDateTime { get; set; }
        [Required]
        public string? TestExecutionId { get; set; }
        public string? FileExtension { get; set; }
        public string? ContainerName { get; set; }
    }
}
