using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Responses
{
    public sealed record SendMessageResponse(Guid ConversationId,Guid MessageId);
}
