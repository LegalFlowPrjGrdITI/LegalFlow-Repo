

namespace LegalFlow.API.Controllers.Documents
{
    [ApiController]
    public class DocumentsController : AppControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public DocumentsController(IWebHostEnvironment env)
        {
            _env = env;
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

            var command = new AddDocumentCommand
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

        [HttpGet(Routing.DocumentRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetDocumentsByCaseIdQuery(caseId)));

        [HttpGet(Routing.DocumentRouting.GetById)]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
            => NewResult(await _mediator.Send(new GetDocumentByIdQuery(id)));

        [HttpPut(Routing.DocumentRouting.Edit)]
        public async Task<IActionResult> Edit([FromBody] EditDocumentCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpDelete(Routing.DocumentRouting.Delete)]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
            => NewResult(await _mediator.Send(new DeleteDocumentCommand(id)));
    }
}