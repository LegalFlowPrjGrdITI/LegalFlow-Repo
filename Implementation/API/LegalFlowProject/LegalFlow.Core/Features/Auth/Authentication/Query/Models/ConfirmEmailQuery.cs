namespace LegalFlow.Core.Features.ConfirmEmailFeature.Query.Models;

public class ConfirmEmailQuery : IRequest<Response<string>>
{
    public Guid UserId { get; set; }
    public string Code { get; set; }
}
