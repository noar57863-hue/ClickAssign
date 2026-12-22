using Microsoft.AspNetCore.Http;

namespace BLL.Services
{
    // רק השירות הזה שומר ומוחק קבצי תמונה
    public class ImageService : IImageService
    {
        private const long MaxSize = 5 * 1024 * 1024;
        private static readonly string[] Allowed = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly string _folder;

        public ImageService(string folder)
        {
            _folder = folder;
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!Allowed.Contains(extension))
                throw new ArgumentException("מותר להעלות רק jpg, png או webp");

            if (file.Length == 0)
                throw new ArgumentException("הקובץ ריק");

            if (file.Length > MaxSize)
                throw new ArgumentException("הקובץ גדול מדי (עד 5MB)");

            // שם חדש וייחודי, לא השם שהמשתמש נתן
            var fileName = Guid.NewGuid() + extension;

            using (var stream = File.Create(Path.Combine(_folder, fileName)))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }

        public void Delete(string fileName)
        {
            var path = Path.Combine(_folder, fileName);
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
