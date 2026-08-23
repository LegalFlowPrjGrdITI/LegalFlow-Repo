using LegalFlow.Application.Common.Interfaces;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Queries;

internal sealed class GetUnreadChatCountQueryHandler
    : ResponseHandler, IRequestHandler<GetUnreadChatCountQuery, Response<int>>
{
    private readonly ICurrentUserService currentUserService;
    private readonly IRepositoryManager repositoryManager;

    public GetUnreadChatCountQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        ICurrentUserService currentUserService,
        IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        this.currentUserService = currentUserService;
        this.repositoryManager = repositoryManager;
    }

    public async Task<Response<int>> Handle(
        GetUnreadChatCountQuery request,
        CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAuthenticated)
            return Success(0);

        var count = await repositoryManager.ClientMessageRepository
            .GetTotalUnreadCountAsync(
                currentUserService.UserId,
                currentUserService.IsInRole("Lawyer"),
                cancellationToken);

        return Success(count);
    }
}
