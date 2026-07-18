using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;
using LegalFlow.Core.Features.DocumentsManage.Command.Handles.Commands.Models;
using LegalFlow.Entities.Models.Docs;
using System.Text.Encodings.Web;
using Document = LegalFlow.Entities.Models.Docs.Document;

namespace LegalFlow.Core.Features.DocumentsManage.Command.Handles.Commands.Handlers;

public class GenerateDocumentCommandHandler
: ResponseHandler, IRequestHandler<GenerateDocumentCommand, Response<Guid>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;

    public GenerateDocumentCommandHandler(
         IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repository,
        IMediator mediator) : base(stringLocalizer)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<Response<Guid>> Handle(GenerateDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var currentUserId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var doc = request.GenerateDocumentRequest;
            // Create Document

            var document = new Document(
                fileName: "",
                filePath: "",
                contentType: "",
                fileSize: 0,
                uploadedByUserId: currentUserId
            );
            document.Id = Guid.NewGuid();

            // Sections
            var sectionOrder = 1;

            var documentObject = new
            {
                Title = doc.DocumentTitle,
                Sections = doc.Sections.Select(section => new
                {
                    Title = section.Title,
                    Fields = section.Fields.Select(field => new
                    {
                        Label = field.Label,
                        Values = field.Values
                    })
                })
            };

            document.DocumentJson = JsonSerializer.Serialize(
                documentObject,
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping

                });

            foreach (var sectionDto in doc.Sections)
            {
                var section = new DocumentSection(document.Id, sectionDto.Title, sectionOrder++);
                var fieldOrder = 1;

                foreach (var fieldDto in sectionDto.Fields)
                {
                    var field = new DocumentField(section.Id, fieldDto.Label, fieldOrder++);

                    var valueOrder = 1;
                    int sz = fieldDto.Values.Count();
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

            return Success<Guid>(document.Id, null, "Success Generated Document");
        }
        catch (Exception)
        {
            return BadRequest<Guid>("Failed Generated Document");

        }
        //catch (Exception ex)
        //{
        //    return BadRequest<Guid>(ex.Message);
        //}
    }
}
