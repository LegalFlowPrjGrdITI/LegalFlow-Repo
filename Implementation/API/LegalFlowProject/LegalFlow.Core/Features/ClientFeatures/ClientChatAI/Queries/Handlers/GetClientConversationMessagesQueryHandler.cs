using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Models;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Handlers;


public class GetClientConversationMessagesQueryHandler
    : ResponseHandler, IRequestHandler<GetClientConversationMessagesQuery, Response<List<ClientChatMessageDto>>>
{
    private readonly IRepositoryManager _repository;

    public GetClientConversationMessagesQueryHandler(
        IRepositoryManager repository, IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _repository = repository;
    }

    public async Task<Response<List<ClientChatMessageDto>>> Handle(
        GetClientConversationMessagesQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Fetch Conversation with Messages and Findings using NoTracking for optimized read performance
        var conversation = await _repository.ConversationClientAI
            .GetTableNoTracking()
            .Include(c => c.Messages)
                .ThenInclude(m => m.Findings)
            .FirstOrDefaultAsync(c => c.Id == request.ConversationId, cancellationToken);

        if (conversation == null)
        {
            return new Response<List<ClientChatMessageDto>>("المحادثة غير موجودة.");
        }

        // 2. Map Entities to DTOs ordered by Creation Time
        var messageDtos = conversation.Messages
            .OrderBy(m => m.CreatedAt)
            .Select(m => new ClientChatMessageDto(
                m.Id,
                (int)m.Role,
                (int)m.Type,
                m.Content,
                m.FilePath,
                m.CreatedAt,
                m.Findings.Select(f => new ClientAnalysisFindingDto(
                    f.ClauseTitle,
                    f.IssueDescription,
                    f.Recommendation,
                    (int)f.RiskLevel
                )).ToList()
            )).ToList();

        // 3. Return wrapped successful response
        return new Response<List<ClientChatMessageDto>>(messageDtos, "تم جلب رسائل المحادثة بنجاح.");
    }
}