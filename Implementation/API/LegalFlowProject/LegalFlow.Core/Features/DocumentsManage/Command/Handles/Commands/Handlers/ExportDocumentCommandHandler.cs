using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;
using LegalFlow.Entities.Models.Docs;
using Document = LegalFlow.Entities.Models.Docs.Document;

namespace LegalFlow.Core.Features.DocumentsManage.Command.Handles.Commands.Handlers;

public class ExportDocumentCommandHandler
: IRequestHandler<ExportDocumentCommand, byte[]>
{
    private readonly IAIManager _ai;
    private readonly IRepositoryManager _repository;
    private readonly IWebHostEnvironment _environment;
    private readonly IMediator _mediator;

    public ExportDocumentCommandHandler(
        IAIManager ai,
        IRepositoryManager repository,
        IWebHostEnvironment environment,
        IMediator mediator)
    {
        _ai = ai;
        _repository = repository;
        _environment = environment;
        _mediator = mediator;
    }

    public async Task<byte[]> Handle(ExportDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {

            var currentUserId = (await _mediator.Send(new GetUserIdQuery())).Data;

            // Generate File

            byte[] fileBytes = request.Format.Equals("pdf",
                    StringComparison.OrdinalIgnoreCase)
                ? await _ai.ExportDocumentService.ExportPdfAsync(
                    request.DocumentTitle,
                    request.Sections)
                : await _ai.ExportDocumentService.ExportWordAsync(
                    request.DocumentTitle,
                    request.Sections);

            // Save File
            var extension = request.Format.ToLower();

            var fileName = $"{Guid.NewGuid()}.{extension}";

            var folder = Path.Combine(_environment.WebRootPath, "generated-documents");

            Directory.CreateDirectory(folder);

            var physicalPath = Path.Combine(folder, fileName);

            await File.WriteAllBytesAsync(
                physicalPath,
                fileBytes,
                cancellationToken);

            // Create Document

            var document = new Document(
                fileName: fileName,
                filePath: physicalPath,
                contentType: extension == "pdf"
                    ? "application/pdf"
                    : "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                fileSize: fileBytes.LongLength,
                uploadedByUserId: currentUserId
            );

            document.MarkCompleted();

            // Sections
            var sectionOrder = 1;

            foreach (var sectionDto in request.Sections)
            {
                var section = new DocumentSection(
                    document.Id,
                    sectionDto.Title,
                    sectionOrder++);

                var fieldOrder = 1;

                foreach (var fieldDto in sectionDto.Fields)
                {
                    var field = new DocumentField(
                        section.Id,
                        fieldDto.Label,
                        fieldOrder++);

                    var valueOrder = 1;

                    foreach (var value in fieldDto.Values)
                    {
                        var fieldValue = new DocumentFieldValue(
                            field.Id,
                            value,
                            valueOrder++
                        );

                        field.AddValue(fieldValue);
                    }

                    section.AddField(field);
                }

                document.AddSection(section);
            }

            // Save
            await _repository.DocumentRepository.AddAsync(document);
            await _repository.DocumentRepository.SaveChangesAsync();

            return fileBytes;

        }
        catch (Exception)
        {

            throw;
        }
    }
}
