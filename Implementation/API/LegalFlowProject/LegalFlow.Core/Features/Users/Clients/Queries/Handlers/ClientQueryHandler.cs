using LegalFlow.Core.Features.Users.Clients.Queries.Models;
using LegalFlow.Core.Features.Users.Clients.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Users.Clients.Queries.Handlers
{
    public class ClientQueryHandler : ResponseHandler,
        IRequestHandler<SearchClientQuery, Response<List<ClientResponse>>>,
        IRequestHandler<GetClientByIdQuery, Response<ClientResponse>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;

        public ClientQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<List<ClientResponse>>> Handle(SearchClientQuery request, CancellationToken cancellationToken)
        {
            var term = request.SearchTerm?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(term))
                return Success(new List<ClientResponse>());

            var clients = await _repositoryManager.ClientRepository
                .GetTableNoTracking()
                .Where(c => c.NationalId == term
                         || c.PhoneNumber == term
                         || c.Email == term)
                .ToListAsync(cancellationToken);

            return Success(_mapper.Map<List<ClientResponse>>(clients));
        }

        public async Task<Response<ClientResponse>> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
        {
            var client = await _repositoryManager.ClientRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (client == null) return NotFound<ClientResponse>();

            return Success(_mapper.Map<ClientResponse>(client));
        }
    }
}
