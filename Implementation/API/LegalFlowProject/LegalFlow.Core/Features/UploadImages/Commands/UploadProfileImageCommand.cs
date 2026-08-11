public sealed record UploadProfileImageCommand(
    IFormFile Image
) : IRequest<Response<string>>;