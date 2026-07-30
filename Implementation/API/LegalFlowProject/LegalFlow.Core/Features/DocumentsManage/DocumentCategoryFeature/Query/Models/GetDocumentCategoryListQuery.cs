

using LegalFlow.Core.Features.Documents.DocumentCategoryFeature.Queries.Results;

namespace LegalFlow.Core.Features.Documents.DocumentCategoryFeature.Queries.Models;

public record GetDocumentCategoryListQuery : IRequest<Response<List<DocumentCategoryResponse>>>;

