using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientChat.Commands
{
    public sealed record MarkMessagesAsReadCommand(
    Guid ReceiverId)
    : IRequest<Response<string>>;
}
