using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models;
using LegalFlow.Core.Features.CaseFeatures.Sessions.Queries.Models;

using LegalFlow.Core.Features.Sessions.Queries.Models;
using MediatR;

namespace LegalFlow.API.Controllers.Cases
{
    [Authorize]
    public class SessionsController : AppControllerBase
    {
        [HttpPost(Routing.SessionRouting.Add)]
        public async Task<IActionResult> Add(
            [FromBody] AddSessionCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpPut(Routing.SessionRouting.Edit)]
        public async Task<IActionResult> Edit(
            [FromBody] EditSessionCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpDelete(Routing.SessionRouting.Delete)]
        public async Task<IActionResult> Delete(Guid id)
            => NewResult(await _mediator.Send(
                new DeleteSessionCommand(id)));


        [HttpGet(Routing.SessionRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId(
            [FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(
                new GetSessionsByCaseIdQuery(caseId)));


        [HttpGet(Routing.SessionRouting.Calendar)]
        public async Task<IActionResult> GetCalendar()
            => NewResult(await _mediator.Send(
                new GetCalendarSessionsQuery()));

        [HttpGet(Routing.SessionRouting.GetById)]
        public async Task<IActionResult> GetById(Guid id)
        {
            return NewResult(
               await _mediator.Send(
                  new GetSessionByIdQuery(id)
               )
            );
        }

         [HttpPost(Routing.SessionRouting.sendDeminders)]
            public async Task<IActionResult> SendSessionReminders()
            {
                var response = await _mediator.Send(new SendSessionRemindersCommand());
                return NewResult(response);
            }
    
        }
 
}