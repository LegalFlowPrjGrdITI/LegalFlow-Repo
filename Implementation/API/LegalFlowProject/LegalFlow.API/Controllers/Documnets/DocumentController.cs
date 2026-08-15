using LegalFlow.Core.Features.AI.Qdrant.Commands.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Query.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

namespace LegalFlow.API.Controllers.Documnets;

public class DocumentController : AppControllerBase
{
    private readonly IWebHostEnvironment _env;

    public DocumentController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost(Routing.DocumentRouting.ImproveSections)]
    public async Task<IActionResult> ImproveSections([FromBody] ImproveDocumentSectionsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
    #region Create

    [HttpPost(Routing.DocumentRouting.GenerateDocument)]
    public async Task<IActionResult> GenerateDocument([FromBody] GenerateDocumentCommand query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpPost(Routing.DocumentRouting.Add)]
    public async Task<IActionResult> Add([FromForm] AddDocumentCommand command)
    {
        var response = await _mediator.Send(command);

        return NewResult(response);
    }
    [HttpPost(Routing.DocumentRouting.AddDocumentByLawyer)]
    public async Task<IActionResult> AddDocumentByLawyer([FromForm] AddDocumentByLawyerCommand command)
    {
        var response = await _mediator.Send(command);

        return NewResult(response);
    }
    #endregion

    [HttpPost(Routing.DocumentRouting.Export)]
    public async Task<IActionResult> Export([FromBody] ExportDocumentCommand command)
    {
        var file = await _mediator.Send(command);

        var contentType =
            command.Format.ToLower() == "pdf"
                ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        var extension =
            command.Format.ToLower() == "pdf"
                ? "pdf"
                : "docx";

        return File(
            file.Data,
            contentType,
            $"document.{extension}");
    }

    [HttpPost(Routing.DocumentRouting.Upload)]
    [RequestSizeLimit(50_000_000)]
    public async Task<IActionResult> Upload([FromForm] UploadDocumentRequest request)
    {
        if (request.File == null || request.File.Length == 0)
            return BadRequest("No File uploaded");

        var folderName = request.CaseId.ToString() ?? "general";
        var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", folderName);
        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}_{request.File.FileName}";
        var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await request.File.CopyToAsync(stream);
        }

        var command = new AddCaseDocumentCommand
        {
            CaseId = request.CaseId,
            FileName = request.File.FileName,
            FilePath = $"/uploads/{folderName}/{uniqueFileName}",
            FileType = request.File.ContentType,
            Size = request.File.Length,
            DocumentCategoryId = request.DocumentCategoryId,
            IsConfidential = request.IsConfidential
        };

        return NewResult(await _mediator.Send(command));
    }


    #region Read
    [HttpGet(Routing.DocumentRouting.GetDocumentJsonById)]
    public async Task<IActionResult> GetDocumentJsonById([FromQuery] GetDocumentJsonByIdQuery query)
        => NewResult(await _mediator.Send(query));

    [HttpGet(Routing.DocumentRouting.GetByLawyerId)]
    public async Task<IActionResult> GetByLawyerId([FromRoute] Guid categoryId)
        => NewResult(await _mediator.Send(new GetDocumentByLaywerIdQuery(categoryId)));

    [HttpGet(Routing.DocumentRouting.GetDocumentsByLawyerId)]
    public async Task<IActionResult> GetDocumentsByLawyerId([FromRoute] Guid lawyerId)
        => NewResult(await _mediator.Send(new GetLawyerDocumentsQuery(lawyerId)));

    [HttpGet(Routing.DocumentRouting.GetLawyerCaseDocumentList)]
    public async Task<IActionResult> GetLawyerCaseDocumentList([FromQuery] GetLawyerCaseDocumentListQuery query)
        => NewResult(await _mediator.Send(query));

    [HttpGet(Routing.DocumentRouting.GetByCaseId)]
    public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
    => NewResult(await _mediator.Send(new GetDocumentsByCaseIdQuery(caseId)));

    [HttpGet(Routing.DocumentRouting.GetById)]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
        => NewResult(await _mediator.Send(new GetDocumentByIdQuery(id)));


    [HttpGet(Routing.DocumentRouting.GetFile)]
    public async Task<IActionResult> GetDocumentFile([FromRoute] Guid id)
    {
        var response = await _mediator.Send(new GetDocumentFileQuery(id));

        if (!response.Succeeded || response.Data.FileBytes == null)
        {
            return NotFound(response.Message);
        }

        var (fileBytes, contentType, fileName) = response.Data;

        return File(fileBytes, contentType, fileName);
    }

    #endregion

    #region Edit

    [HttpPut(Routing.DocumentRouting.Edit)]
    public async Task<IActionResult> Edit([FromBody] EditDocumentCommand command)
        => NewResult(await _mediator.Send(command));
    #endregion

    #region Delete  
    [HttpDelete(Routing.DocumentRouting.Delete)]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
        => NewResult(await _mediator.Send(new DeleteDocumentCommand(id)));

    [HttpDelete(Routing.DocumentRouting.DeleteFromQdrant)]
    public async Task<IActionResult> DeleteFromQdrant([FromRoute] Guid id)
        => NewResult(await _mediator.Send(new DeleteDocumentPointFromQdrantCommand(id)));

    [HttpDelete(Routing.DocumentRouting.DeleteCaseDocument)]
    public async Task<IActionResult> DeleteDocument([FromRoute] Guid id)
    {
        var response = await _mediator.Send(new DeleteDocumentCommand(id));
        return Ok(response);
    }
    #endregion

}