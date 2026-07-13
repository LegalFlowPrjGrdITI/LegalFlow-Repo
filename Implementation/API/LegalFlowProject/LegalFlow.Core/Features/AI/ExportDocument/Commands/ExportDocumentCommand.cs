using LegalFlow.Entities.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;


namespace LegalFlow.Core.Features.AI.ExportDocument.Commands
{
    public record ExportDocumentCommand(
     List<ExportSection> Sections,
     string Format
 ) : IRequest<byte[]>;
}
