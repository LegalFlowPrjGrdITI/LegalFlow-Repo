using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Infrastructure.IRepository.Cloudinary;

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
        ICloudinaryService cloudinaryService,IStringLocalizer<SharedResources> stringLocalizer): base(stringLocalizer)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
        _cloudinaryService = cloudinaryService;
    }

    public async Task<Response<string>> Handle(
     UploadProfileImageCommand request,
     CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(_currentUserService.UserId.ToString());

        if (user is null)
            return NotFound<string>("User not found.");

        if (!string.IsNullOrWhiteSpace(user.ImagePublicId))
        {
            await _cloudinaryService.DeleteImageAsync(user.ImagePublicId);
        }

        var uploadResult = await _cloudinaryService.UploadImageAsync(request.Image);

        user.ImageUrl = uploadResult.Url;
        user.ImagePublicId = uploadResult.PublicId;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return BadRequest<string>("Failed to update profile image.");

        return Success(user.ImageUrl);
    }
}