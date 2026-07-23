public record ExportDocumentCommand(
    Guid documentId, string Format
) : IRequest<Response<byte[]>>;



