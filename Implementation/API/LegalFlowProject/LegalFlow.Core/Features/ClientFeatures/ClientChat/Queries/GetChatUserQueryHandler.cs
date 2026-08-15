using LegalFlow.Core.Features.ClientFeatures.ClientChat.Responses;
using LegalFlow.Infrastructure.IRepository.Lawyers;

public sealed class GetChatUserQueryHandler
    : ResponseHandler,
      IRequestHandler<GetChatUserQuery, Response<ChatUserDto>>
{
    private readonly IRepositoryManager repositoryManager;

    public GetChatUserQueryHandler(IRepositoryManager repositoryManager)
    {
        this.repositoryManager = repositoryManager;
    }

    public async Task<Response<ChatUserDto>> Handle(
        GetChatUserQuery request,
        CancellationToken cancellationToken)
    {
        var lawyer = await repositoryManager.LawyerRepository
            .GetLawyerDetailsAsync(
                request.UserId);

        if (lawyer is null)
        {
            return NotFound<ChatUserDto>(
                "المحامي غير موجود");
        }

        var dto = new ChatUserDto
        {
            UserId = lawyer.Id,
            Name = lawyer.Name,
            ImageUrl = lawyer.ImageUrl,
            IsOnline = false
        };

        return Success(dto);
    }
}