using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Infrastructure.IRepository.Cloudinary;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

public class UploadProfileImageCommandHandler
    : ResponseHandler,
      IRequestHandler<UploadProfileImageCommand, Response<string>>
{
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICloudinaryService _cloudinaryService;

    public UploadProfileImageCommandHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        ICloudinaryService cloudinaryService,
        IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
        _cloudinaryService = cloudinaryService;
    }

    public async Task<Response<string>> Handle(
        UploadProfileImageCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Unauthorized<string>("User is not authenticated.");

        if (request.Image is null || request.Image.Length == 0)
            return BadRequest<string>("Image is required.");

        var user = await _userManager.FindByIdAsync(
            _currentUserService.UserId.ToString());

        if (user is null)
            return NotFound<string>("User not found.");

        // Keep old image public id before changing anything
        var oldPublicId = user.ImagePublicId;

        // Upload new image first
        var uploadResult =
            await _cloudinaryService.UploadImageAsync(
                request.Image);

        // Update user with new image
        user.ImageUrl = uploadResult.Url;
        user.ImagePublicId = uploadResult.PublicId;

        var result =
            await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            // New image was uploaded but DB update failed.
            // Delete the newly uploaded image to avoid orphaned files.
            await _cloudinaryService.DeleteImageAsync(
                uploadResult.PublicId);

            return BadRequest<string>(
                "Failed to update profile image.");
        }

        // Delete old image only after DB update succeeds.
        // تنظيف الصورة القديمة مش المفروض يفشّل الرفع لو حصل فيه مشكلة.
        if (!string.IsNullOrWhiteSpace(oldPublicId))
        {
            try
            {
                await _cloudinaryService.DeleteImageAsync(
                    oldPublicId);
            }
            catch
            {
                // ملف قديم متعلق — مش مشكلة تمنع نجاح العملية
            }
        }

        return Success(user.ImageUrl);
    }
}