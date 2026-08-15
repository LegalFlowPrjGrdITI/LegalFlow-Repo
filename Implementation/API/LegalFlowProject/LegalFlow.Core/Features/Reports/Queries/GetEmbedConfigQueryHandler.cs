using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Infrastructure.PowerBI;

namespace LegalFlow.Core.Features.Reports.Queries;

public class GetEmbedConfigQueryHandler : ResponseHandler,
    IRequestHandler<GetEmbedConfigQuery, Response<PowerBiEmbedConfig>>
{
    private readonly IPowerBiService _powerBiService;
    private readonly ICurrentUserService _currentUserService;

    public GetEmbedConfigQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IPowerBiService powerBiService,
        ICurrentUserService currentUserService) : base(stringLocalizer)
    {
        _powerBiService = powerBiService;
        _currentUserService = currentUserService;
    }

    public async Task<Response<PowerBiEmbedConfig>> Handle(GetEmbedConfigQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Unauthorized<PowerBiEmbedConfig>();

        var config = await _powerBiService.GetEmbedConfigAsync(_currentUserService.UserId, cancellationToken);
        if (config == null)
            return BadRequest<PowerBiEmbedConfig>("Power BI report not found.");

        return Success(config);
    }
}
