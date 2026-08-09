using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models.LegalFlow.Core.Features.Sessions.Commands.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Sessions.Commands.Handlers
{
    public class EditSessionHandler
        : ResponseHandler,
        IRequestHandler<EditSessionCommand, Response<string>>
    {

        private readonly IRepositoryManager _repositoryManager;


        public EditSessionHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager)
            : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
        }



        public async Task<Response<string>> Handle(
            EditSessionCommand request,
            CancellationToken cancellationToken)
        {

            var session = await _repositoryManager.SessionRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);



            if (session == null)
                return NotFound<string>();



            session.CaseId = request.CaseId;

            session.Number = request.Number.Trim();

            session.Title = request.Title.Trim();

            session.Type = request.Type;

            session.Status = request.Status;

            session.Date = request.Date;

            session.StartAt = request.StartAt;

            session.EndAt = request.EndAt;

            session.Location = request.Location;

            session.Notes = request.Notes;



            await _repositoryManager.SessionRepository
                .UpdateAsync(session);



            await _repositoryManager.SessionRepository
                .SaveChangesAsync();



            return Success("Session updated successfully");

        }

    }
}