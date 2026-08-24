using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Entities.Models.Auth;
using LegalFlow.Infrastructure.IRepository.Cloudinary;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace LegalFlow.Core.Features.Users.Commands.UpdateProfileImage;

public sealed class UpdateProfileImageCommandHandler
    : IRequestHandler<UpdateProfileImageCommand, string>
{
    private readonly UserManager<User> _userManager;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly ICurrentUserService _currentUserService;

    public UpdateProfileImageCommandHandler(
        UserManager<User> userManager,
        ICloudinaryService cloudinaryService,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _cloudinaryService = cloudinaryService;
        _currentUserService = currentUserService;
    }

    public async Task<string> Handle(
        UpdateProfileImageCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated.");

        if (request.Image is null || request.Image.Length == 0)
            throw new ArgumentException("Image is required.");

        var user = await _userManager.FindByIdAsync(
            _currentUserService.UserId.ToString());

        if (user is null)
            throw new KeyNotFoundException("User not found.");

        // Delete old image — تنظيف الصورة القديمة مش المفروض يفشّل الرفع
        if (!string.IsNullOrWhiteSpace(user.ImagePublicId))
        {
            try
            {
                await _cloudinaryService.DeleteImageAsync(
                    user.ImagePublicId);
            }
            catch
            {
                // ملف قديم متعلق — مش مشكلة تمنع نجاح العملية
            }
        }

        // Upload new image
        var uploadResult =
            await _cloudinaryService.UploadImageAsync(
                request.Image);

        // Update User
        user.ImageUrl = uploadResult.Url;
        user.ImagePublicId = uploadResult.PublicId;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(
                    ", ",
                    result.Errors.Select(x => x.Description)));
        }

        return user.ImageUrl;
    }
}