using LegalFlow.Core.Features.Sessions.Queries.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Sessions.Queries.Handlers
{
    public class GetSessionByIdHandler :
  ResponseHandler,
  IRequestHandler<GetSessionByIdQuery, Response<SessionDetailsResponse>>
    {

        private readonly IRepositoryManager _repositoryManager;


        public GetSessionByIdHandler(
        IStringLocalizer<SharedResources> localizer,
        IRepositoryManager repositoryManager)
        : base(localizer)
        {
            _repositoryManager = repositoryManager;
        }



        public async Task<Response<SessionDetailsResponse>> Handle(
        GetSessionByIdQuery request,
        CancellationToken cancellationToken)
        {


            var session =
            await _repositoryManager.SessionRepository
            .GetTableNoTracking()
            .Include(x => x.Case)
            .Where(x => x.Id == request.Id)
            .Select(x => new SessionDetailsResponse
            {

                Id = x.Id,

                Number = x.Number,

                Title = x.Title,


                Date = x.Date,

                StartAt = x.StartAt,

                EndAt = x.EndAt,


                Type = x.Type,

                Status = x.Status,


                Notes = x.Notes,

                Location = x.Location,


                CaseId = x.CaseId,

                CaseNumber = x.Case.Number,

                CaseTitle = x.Case.Title


            })
            .FirstOrDefaultAsync(cancellationToken);



            if (session == null)
                return NotFound<SessionDetailsResponse>();


            return Success(session);


        }

    }
}