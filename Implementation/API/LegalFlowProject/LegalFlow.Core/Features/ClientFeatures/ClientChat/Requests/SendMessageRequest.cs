using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Requests
{
    public sealed record SendMessageRequest(Guid LawyerId,string Text);

}
