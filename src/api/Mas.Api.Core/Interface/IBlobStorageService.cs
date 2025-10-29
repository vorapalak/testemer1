using Mas.Api.Core.Models;

namespace Mas.Api.Core.Interface
{
    public interface IBlobStorageService
    {
        Task<ActionResponse> SaveFileToBlobAsync(FileUploadRequest fileUploadRequest);
    }
}
