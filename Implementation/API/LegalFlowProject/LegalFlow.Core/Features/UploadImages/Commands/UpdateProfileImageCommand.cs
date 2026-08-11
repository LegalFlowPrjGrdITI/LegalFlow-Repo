using MediatR;
using Microsoft.AspNetCore.Http;

namespace LegalFlow.Core.Features.Users.Commands.UpdateProfileImage;

public sealed record UpdateProfileImageCommand(
    IFormFile Image
) : IRequest<string>;