using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models
{
    public record DeleteDocumentPointFromQdrantCommand(Guid Id) : IRequest<Response<string>>;
}
