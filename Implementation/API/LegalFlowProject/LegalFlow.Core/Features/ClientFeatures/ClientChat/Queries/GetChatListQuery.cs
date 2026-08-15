using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Queries
{
    public sealed record GetChatListQuery
    : IRequest<Response<List<ChatListResponse>>>;
}
