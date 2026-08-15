using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Commands
{
    public sealed record MarkMessagesAsReadCommand(
    Guid ReceiverId)
    : IRequest<Response<string>>;
}
