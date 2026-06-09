namespace LegalFlow.Core.Features.Authorization.Commands.Models;

public class UpdateUserClaimsCommand : UpdateUserClaimsRequest, IRequest<Response<string>>
{
}
