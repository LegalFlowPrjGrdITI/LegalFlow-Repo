
using LegalFlow.Core.Bases;
using LegalFlow.Core.Features.Consultations.Commands.Models;
using LegalFlow.Core.Features.Consultations.Queries.Models;
using System.Security.Claims;
using static LegalFlow.Entities.AppMetaData.Routing;

namespace LegalFlow.Api.Controllers;

[Authorize]
[ApiController]
public class ConsultationsController : AppControllerBase
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ConsultationsController(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    [HttpPost(ConsultationRouting.Add)]
    [RequestSizeLimit(50_000_000)]
    public async Task<IActionResult> Add([FromForm] AddConsultationCommand command)
        => NewResult(await _mediator.Send(command));

    [HttpPost(ConsultationRouting.Respond)]
    public async Task<IActionResult> Respond([FromBody] RespondToConsultationCommand command)
        => NewResult(await _mediator.Send(command));

    [HttpGet(ConsultationRouting.GetMine)]
    public async Task<IActionResult> GetMine()
        => NewResult(await _mediator.Send(new GetMyConsultationsQuery()));
    [Authorize(Roles = "Lawyer")]
    [HttpPost(ConsultationRouting.AddFee)]
    public async Task<IActionResult> AddOrUpdateFees([FromBody] AddOrUpdateConsultationFeeCommand command)
        => NewResult(await _mediator.Send(command));

    //[AllowAnonymous]
    [HttpGet(ConsultationRouting.GetLawyerFees)]
    public async Task<IActionResult> GetLawyerFees([FromRoute] Guid lawyerId)
        => NewResult(await _mediator.Send(new GetLawyerConsultationFeesQuery(lawyerId)));

    [HttpGet(ConsultationRouting.GetById)] 
    public async Task<IActionResult> GetById([FromRoute] Guid id)
        => NewResult(await _mediator.Send(new GetConsultationByIdQuery(id)));

    [Authorize(Roles = "Lawyer")]
    [HttpGet(ConsultationRouting.MyFee)]
    public async Task<IActionResult> GetMyFees()
    {
        var lawyerId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);

        if (lawyerId == null)
            return BadRequest("معرف المحامي غير صالح");

        return NewResult(await _mediator.Send(new GetLawyerConsultationFeesQuery(lawyerId.Value)));
    }
    [HttpPost(ConsultationRouting.UpdateStatus)]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateConsultationStatusCommand command)
    => NewResult(await _mediator.Send(command));
}