namespace LegalFlow.Core.Features.ConfirmEmailFeature.Query.Models;

public class ConfirmEmailQuery : IRequest<Response<string>>
{
    public string UserId { get; set; }
    public string Code { get; set; }
}
