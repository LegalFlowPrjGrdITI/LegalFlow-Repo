using LegalFlow.Entities.Models;

public record ExportDocumentCommand(
    string DocumentTitle,
    List<ExportSection> Sections,
    string Format
) : IRequest<byte[]>;
