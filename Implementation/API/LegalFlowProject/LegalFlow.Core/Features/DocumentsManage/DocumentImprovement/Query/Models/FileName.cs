using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.DTOs;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

public record SearchCasesQuery(string QueryText, float MinimumScore = 0.60f, int Limit = 10)
    : IRequest<Response<List<CaseSearchResultDto>>>;