using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using LegalFlow.Infrastructure.AI.Abstractions;



namespace LegalFlow.Core.Features.AI.ExportDocument.Commands.Handlers
{
    public class ExportDocumentCommandHandler
    : IRequestHandler<ExportDocumentCommand, byte[]>
    {
        private readonly IAIManager _ai;

        public ExportDocumentCommandHandler(IAIManager ai)
        {
            _ai = ai;
        }

        public async Task<byte[]> Handle(
            ExportDocumentCommand request,
            CancellationToken cancellationToken)
        {
            if (request.Format.ToLower() == "pdf")
            {
                return await _ai.ExportDocumentService.ExportPdfAsync(request.Sections);
            }

            return await _ai.ExportDocumentService.ExportWordAsync(request.Sections);
        }
    }
}