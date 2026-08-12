
using LegalFlow.Core.Features.azure.Commands.Models;
using MediatR;

namespace LegalFlow.API.Controllers
{
    [ApiController]
    [Route("api/document")]
    public class DocumentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DocumentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] UploadDocumentRequest request)
        {
            var result = await _mediator.Send(new UploadDocumentCommand
            {
                File = request.File,
                DocumentId = request.DocumentId
            });

            return Ok(result);
        }
    }
}