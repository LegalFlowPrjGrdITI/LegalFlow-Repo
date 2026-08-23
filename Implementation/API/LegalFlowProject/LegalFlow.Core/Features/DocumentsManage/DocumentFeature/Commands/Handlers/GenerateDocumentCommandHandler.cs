using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Handlers;

// lawyer use it to generate document and improve it 
public class GenerateDocumentCommandHandler
: ResponseHandler, IRequestHandler<GenerateDocumentCommand, Response<Guid>>
{
    #region Fields

    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;

    #endregion

    #region CTORs
    public GenerateDocumentCommandHandler(
   IStringLocalizer<SharedResources> stringLocalizer,
  IRepositoryManager repository,
  IMediator mediator) : base(stringLocalizer)
    {
        _repository = repository;
        _mediator = mediator;
    }
    #endregion

    #region Handlers
    // save file section in database only 
    public async Task<Response<Guid>> Handle(GenerateDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var currentUserId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var doc = request.GenerateDocumentRequest;

            // Create Document
            var document = new Document(
               fileName: doc.DocumentTitle,
                filePath: "",
                contentType: "",
                fileSize: 0,
                createdByUserId: currentUserId
            );
            document.Id = Guid.NewGuid();

            // Sections
            var sectionOrder = 1;

            // convert object to json to save json text in database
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

            // فهرسة المستند في محرك البحث الذكي
            BackgroundJob.Enqueue<IMediator>(m =>
                m.Send(new IndexDocumentCommand(document.Id, currentUserId), CancellationToken.None));

            return Success<Guid>(document.Id, null, "تمت انشاء الملف بنجاح");
        }
        catch (Exception ex)
        {
            //return BadRequest<Guid>("فشل في انشاء الملف");
            return BadRequest<Guid>(ex.InnerException?.Message);

        }
    }

    #endregion

}
