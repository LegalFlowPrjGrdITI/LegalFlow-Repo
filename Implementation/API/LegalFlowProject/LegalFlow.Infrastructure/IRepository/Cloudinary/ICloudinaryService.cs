using Microsoft.AspNetCore.Http;

namespace LegalFlow.Infrastructure.IRepository.Cloudinary
{
    public interface ICloudinaryService
    {
        /// <summary>هل إعدادات Cloudinary موجودة؟ لو لأ، المرفقات بتتخطى بدل ما الطلب يفشل.</summary>
        bool IsConfigured { get; }

        // Profile Images
        Task<CloudinaryUploadResult> UploadImageAsync(IFormFile file);

        Task DeleteImageAsync(string publicId);

        // Chat Files
        Task<CloudinaryUploadResult> UploadFileAsync(IFormFile file);

        Task DeleteFileAsync(string publicId);
    }
}