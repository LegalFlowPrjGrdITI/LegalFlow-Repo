using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientChat.Requests
{
    public sealed record SendMessageRequest(Guid LawyerId,string Text);

}
