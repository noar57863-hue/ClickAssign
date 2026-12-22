using Microsoft.AspNetCore.Http;

namespace BLL.Services
{
    public interface IImageService
    {
        Task<string> SaveAsync(IFormFile file);
        void Delete(string fileName);
    }
}
