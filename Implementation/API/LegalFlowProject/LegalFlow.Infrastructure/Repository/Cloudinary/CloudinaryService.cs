using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using LegalFlow.Infrastructure.IRepository.Cloudinary;
using LegalFlow.Infrastructure.Settings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace LegalFlow.Infrastructure.Repository.Cloudinarys
{
    public class CloudinaryService : ICloudinaryService
    {
        private const string LocalPrefix = "local:";

        private readonly CloudinarySettings _settings;
        private readonly Lazy<Cloudinary> _lazyCloudinary;
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CloudinaryService(
            IOptions<CloudinarySettings> settings,
            IWebHostEnvironment environment,
            IHttpContextAccessor httpContextAccessor)
        {
            _settings = settings.Value;
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;

            // Lazy: من غير كده أي Handler بيحقن الخدمة دي كان بيفشل بـ 500
            // ("Cloud name must be specified in Account!") لو إعدادات Cloudinary
            // ناقصة — حتى لو الطلب مفيهوش أي ملف (زي رسالة شات نصية).
            _lazyCloudinary = new Lazy<Cloudinary>(() =>
            {
                if (string.IsNullOrWhiteSpace(_settings.CloudName) ||
                    string.IsNullOrWhiteSpace(_settings.ApiKey) ||
                    string.IsNullOrWhiteSpace(_settings.ApiSecret))
                {
                    throw new InvalidOperationException(
                        "خدمة رفع الملفات غير مهيأة. أضف إعدادات Cloudinary (CloudName / ApiKey / ApiSecret) لتتمكن من إرفاق ملفات.");
                }

                var account = new Account(
                    _settings.CloudName,
                    _settings.ApiKey,
                    _settings.ApiSecret);

                return new Cloudinary(account);
            });
        }

        /// <summary>هل خدمة الرفع مهيأة؟ بتستخدم عشان نتخطى المرفقات بدل ما نفشل الطلب كله.</summary>
        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(_settings.CloudName) &&
            !string.IsNullOrWhiteSpace(_settings.ApiKey) &&
            !string.IsNullOrWhiteSpace(_settings.ApiSecret);

        private Cloudinary _cloudinary => _lazyCloudinary.Value;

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

            // من غير إعدادات Cloudinary بنحفظ على السيرفر نفسه —
            // الرفع لازم يشتغل حتى لو مفيش خدمة خارجية متظبطة
            if (!IsConfigured)
            {
                return await SaveLocallyAsync(
                    file,
                    "profile-images");
            }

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

            if (TryDeleteLocal(publicId))
                return;

            // الـ publicId ده بتاع Cloudinary، ومفيش إعدادات للوصول ليه.
            // الملف القديم هيفضل عندهم لكن ده مش سبب لتعطيل العملية.
            if (!IsConfigured)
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

            if (!IsConfigured)
            {
                return await SaveLocallyAsync(
                    file,
                    "chat-files");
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

            if (TryDeleteLocal(publicId))
                return;

            // الـ publicId ده بتاع Cloudinary، ومفيش إعدادات للوصول ليه.
            // الملف القديم هيفضل عندهم لكن ده مش سبب لتعطيل العملية.
            if (!IsConfigured)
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

        // =========================================================
        // التخزين المحلي (البديل لما Cloudinary مش مهيأ)
        // =========================================================

        /// <summary>
        /// بيحفظ الملف تحت wwwroot/uploads/{category} وبيرجّع رابط كامل.
        /// الـ PublicId بيتخزّن ببادئة "local:" عشان الحذف يعرف إنه ملف محلي.
        /// </summary>
        private async Task<CloudinaryUploadResult> SaveLocallyAsync(
            IFormFile file,
            string category)
        {
            var webRoot = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");
            }

            var relativeFolder = Path.Combine(
                "uploads",
                category,
                DateTime.UtcNow.Year.ToString(),
                DateTime.UtcNow.Month.ToString("00"));

            var absoluteFolder = Path.Combine(
                webRoot,
                relativeFolder);

            Directory.CreateDirectory(absoluteFolder);

            var extension = Path.GetExtension(file.FileName);

            if (string.IsNullOrWhiteSpace(extension))
                extension = GuessExtension(file.ContentType);

            var storedFileName = $"{Guid.NewGuid():N}{extension}";

            var absolutePath = Path.Combine(
                absoluteFolder,
                storedFileName);

            await using (var output = new FileStream(
                absolutePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None))
            {
                await using var input = file.OpenReadStream();
                await input.CopyToAsync(output);
            }

            var relativeUrl = "/" + Path.Combine(
                relativeFolder,
                storedFileName).Replace("\\", "/");

            return new CloudinaryUploadResult
            {
                Url = BuildAbsoluteUrl(relativeUrl),
                PublicId = LocalPrefix + relativeUrl
            };
        }

        /// <summary>
        /// الفرونت شغال على بورت تاني، فالرابط النسبي مش هيوصل للـ API.
        /// بنبني رابط كامل من الريكوست الحالي.
        /// </summary>
        private string BuildAbsoluteUrl(string relativeUrl)
        {
            var request = _httpContextAccessor.HttpContext?.Request;

            if (request is null)
                return relativeUrl;

            return $"{request.Scheme}://{request.Host}{request.PathBase}{relativeUrl}";
        }

        /// <summary>يحذف الملف المحلي؛ بيرجّع false لو الـ publicId مش محلي.</summary>
        private bool TryDeleteLocal(string publicId)
        {
            if (!publicId.StartsWith(LocalPrefix, StringComparison.Ordinal))
                return false;

            var relativeUrl = publicId[LocalPrefix.Length..].TrimStart('/');

            var webRoot = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");
            }

            var absolutePath = Path.Combine(
                webRoot,
                relativeUrl.Replace("/", Path.DirectorySeparatorChar.ToString()));

            try
            {
                if (File.Exists(absolutePath))
                    File.Delete(absolutePath);
            }
            catch
            {
                // فشل حذف ملف قديم مش سبب لتعطيل العملية
            }

            return true;
        }

        private static string GuessExtension(string? contentType) =>
            contentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                "application/pdf" => ".pdf",
                "text/plain" => ".txt",
                _ => ".bin"
            };
    }
}
