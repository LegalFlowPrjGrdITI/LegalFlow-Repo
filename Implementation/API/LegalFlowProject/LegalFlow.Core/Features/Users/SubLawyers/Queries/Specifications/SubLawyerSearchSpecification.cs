using LegalFlow.Core.Features.Users.SubLawyers.Queries.Models;
using LegalFlow.Core.Features.Users.SubLawyers.Queries.Specifications;
using LegalFlow.Infrastructure.Filters.BaseSpecifications;

namespace LegalFlow.Core.Features.Users.SubLawyers.Queries.Specifications;

public class SubLawyerSearchSpecification : BaseSpecification<Lawyer>
{
    public SubLawyerSearchSpecification(Guid supervisorId, string? search, Entities.Enums.Users.UserStatus? status, bool? availability)
    {
        AddCriteria(l =>
            l.SupervisorLawyerId == supervisorId
            && (string.IsNullOrWhiteSpace(search)
                || l.Name.Contains(search)
                || (l.Email != null && l.Email.Contains(search))
                || l.OfficeName.Contains(search)
                || l.BarNumber.Contains(search)
                || l.Government.Contains(search))
            && (!status.HasValue || l.Status == status)
            && (!availability.HasValue || l.Availability == availability));
    }
}
