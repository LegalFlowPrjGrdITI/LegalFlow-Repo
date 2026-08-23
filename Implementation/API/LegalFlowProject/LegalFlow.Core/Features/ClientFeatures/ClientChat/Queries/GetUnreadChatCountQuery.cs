namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Queries;

/// <summary>إجمالي الرسايل غير المقروءة — بيغذّي البادج في السايد بار.</summary>
public sealed record GetUnreadChatCountQuery : IRequest<Response<int>>;
