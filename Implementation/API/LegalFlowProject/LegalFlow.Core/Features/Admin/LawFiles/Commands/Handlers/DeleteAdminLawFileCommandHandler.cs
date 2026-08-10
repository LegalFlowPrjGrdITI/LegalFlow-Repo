using LegalFlow.Core.Features.Admin.LawFiles.Commands.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.LawFiles.Commands.Handlers
{
    public class DeleteAdminLawFileCommandHandler
    : ResponseHandler,
      IRequestHandler<DeleteAdminLawFileCommand, Response<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteAdminLawFileCommandHandler(
            IRepositoryManager repository)
        {
            _repository = repository;
        }


        public async Task<Response<string>> Handle(
            DeleteAdminLawFileCommand request,
            CancellationToken cancellationToken)
        {
            if (_repository.DocumentRepository == null)
            {
                throw new Exception("DocumentRepository is null");
            }


            var document = await _repository.DocumentRepository
                .GetByIdAsync(request.Id);


            if (document == null)
            {
                return NotFound<string>("Document not found");
            }


            if (document == null)
                return NotFound<string>("الملف غير موجود");


            await _repository.DocumentRepository
                .DeleteAsync(document);


            await _repository.SaveChangesAsync();


            return Success("تم حذف الملف بنجاح");
        }
    }
}
