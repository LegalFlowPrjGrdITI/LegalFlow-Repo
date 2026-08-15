using LegalFlow.Core.Bases;
using LegalFlow.Core.Features.ClientFeatures.ClientChat.Responses;
using LegalFlow.Infrastructure.IRepository.Lawyers;
using MediatR;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Commands;

public sealed class StartConversationCommandHandler
    : ResponseHandler,
      IRequestHandler<
          StartConversationCommand,
          Response<StartConversationDto>>
{
    private readonly IRepositoryManager repositoryManager;

    public StartConversationCommandHandler(IRepositoryManager repositoryManager,IStringLocalizer<SharedResources> localizer): base(localizer)
    {
        this.repositoryManager = repositoryManager;
    }

    public async Task<Response<StartConversationDto>> Handle(
        StartConversationCommand request,
        CancellationToken cancellationToken)
    {
        var lawyer = await repositoryManager.LawyerRepository
            .GetLawyerDetailsAsync(
                request.LawyerId);

        if (lawyer is null)
        {
            return NotFound<StartConversationDto>(
                "المحامي غير موجود");
        }

        var result = new StartConversationDto
        {
            UserId = lawyer.Id,
            Name = lawyer.Name,
            ImageUrl = lawyer.ImageUrl,

            // هنحدثها بالـ SignalR بعدين
            IsOnline = false
        };

        return Success(result);
    }
}