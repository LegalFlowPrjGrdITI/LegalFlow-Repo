using Microsoft.AspNetCore.Authentication;

namespace LegalFlow.Core.Features.ExternalLoginFeature.Commands.Models;

public class ConfigureExternalPropertiesCommand : IRequest<Response<AuthenticationProperties>>
{
    public string Provider { get; set; }
    public string RedirectUrl { get; set; }
}

