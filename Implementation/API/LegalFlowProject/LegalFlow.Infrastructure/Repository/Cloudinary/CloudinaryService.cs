using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using LegalFlow.Infrastructure.IRepository.Cloudinary;
using LegalFlow.Infrastructure.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace LegalFlow.Infrastructure.Repository.Cloudinarys
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(
            IOptions<CloudinarySettings> settings)
        {
            var account = new Account(
                settings.Value.CloudName,
                settings.Value.ApiKey,
                settings.Value.ApiSecret);

            _cloudinary = new Cloudinary(account);
        }

        // =========================================================
        // PROFILE IMAGE
        // =========================================================

        public async Task<CloudinaryUploadResult> UploadImageAsync(
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException(
                    "Image file is required.");

            const long maxFileSize = 5 * 1024 * 1024;

            if (file.Length > maxFileSize)
                throw new ArgumentException(
                    "Image size cannot exceed 5 MB.");

            string[] allowedTypes =
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            if (!allowedTypes.Contains(file.ContentType))
                throw new ArgumentException(
                    "Only JPG, PNG and WEBP images are allowed.");

            await using var stream =
                file.OpenReadStream();

            var uploadParams =
                new ImageUploadParams
                {
                    File = new FileDescription(
                        file.FileName,
                        stream),

                    Folder =
                        "legalflow/profile-images"
                };

            var result =
                await _cloudinary.UploadAsync(
                    uploadParams);

            if (result.Error is not null)
                throw new Exception(
                    result.Error.Message);

            return new CloudinaryUploadResult
            {
                Url =
                    result.SecureUrl.AbsoluteUri,

                PublicId =
                    result.PublicId
            };
        }

        // =========================================================
        // DELETE PROFILE IMAGE
        // =========================================================

        public async Task DeleteImageAsync(
            string publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId))
                return;

            var deleteParams =
                new DeletionParams(publicId)
                {
                    ResourceType =
                        ResourceType.Image
                };

            var result =
                await _cloudinary.DestroyAsync(
                    deleteParams);

            if (result.Error is not null)
                throw new Exception(
                    result.Error.Message);
        }

        // =========================================================
        // CHAT FILE
        // =========================================================

        public async Task<CloudinaryUploadResult> UploadFileAsync(
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException(
                    "File is required.");

            // 20 MB
            const long maxFileSize =
                20 * 1024 * 1024;

            if (file.Length > maxFileSize)
                throw new ArgumentException(
                    "File size cannot exceed 20 MB.");

            var allowedTypes =
                new[]
                {
                    // PDF
                    "application/pdf",

                    // Word
                    "application/msword",
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",

                    // Excel
                    "application/vnd.ms-excel",
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",

                    // PowerPoint
                    "application/vnd.ms-powerpoint",
                    "application/vnd.openxmlformats-officedocument.presentationml.presentation",

                    // Text
                    "text/plain",

                    // Images داخل الشات
                    "image/jpeg",
                    "image/png",
                    "image/webp"
                };

            if (!allowedTypes.Contains(
                    file.ContentType,
                    StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "This file type is not allowed.");
            }

            await using var stream =
                file.OpenReadStream();

            var uploadParams =
                new RawUploadParams
                {
                    File = new FileDescription(
                        file.FileName,
                        stream),

                    Folder =
                        "legalflow/chat-files"
                };

            var result =
                await _cloudinary.UploadAsync(
                    uploadParams);

            if (result.Error is not null)
                throw new Exception(
                    result.Error.Message);

            return new CloudinaryUploadResult
            {
                Url =
                    result.SecureUrl.AbsoluteUri,

                PublicId =
                    result.PublicId
            };
        }

        // =========================================================
        // DELETE CHAT FILE
        // =========================================================

        public async Task DeleteFileAsync(
            string publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId))
                return;

            var deleteParams =
                new DeletionParams(publicId)
                {
                    ResourceType =
                        ResourceType.Raw
                };

            var result =
                await _cloudinary.DestroyAsync(
                    deleteParams);

            if (result.Error is not null)
                throw new Exception(
                    result.Error.Message);
        }
    }
}