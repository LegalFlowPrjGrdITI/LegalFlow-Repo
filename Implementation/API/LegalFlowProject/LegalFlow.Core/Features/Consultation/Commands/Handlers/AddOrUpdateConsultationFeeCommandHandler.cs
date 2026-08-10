
using LegalFlow.Core.Features.Consultations.Commands.Models;
using LegalFlow.Entities.Models;


namespace LegalFlow.Core.Features.Consultations.Commands.Handlers;

public class AddOrUpdateConsultationFeeCommandHandler : ResponseHandler, IRequestHandler<AddOrUpdateConsultationFeeCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AddOrUpdateConsultationFeeCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Response<string>> Handle(AddOrUpdateConsultationFeeCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<string>();

        var existingFees = await _repositoryManager.ConsultationFeeRepository
            .GetTableAsTracking()
            .Where(f => f.LawyerId == currentUserId)
            .ToListAsync(cancellationToken);

        foreach (var feeItem in request.Fees)
        {
            var existingFee = existingFees.FirstOrDefault(f => f.Type == feeItem.Type);

            if (existingFee != null)
            {
                existingFee.Price = feeItem.Price;
                existingFee.DurationMinutes = feeItem.DurationMinutes;
                existingFee.UpdatedByUserId = currentUserId;
                await _repositoryManager.ConsultationFeeRepository.UpdateAsync(existingFee);
            }
            else
            {
                var newFee = new ConsultationFee
                {
                    LawyerId = currentUserId.Value,
                    Type = feeItem.Type,
                    Price = feeItem.Price,
                    DurationMinutes = feeItem.DurationMinutes,
                    CreatedByUserId = currentUserId.Value
                };
                await _repositoryManager.ConsultationFeeRepository.AddAsync(newFee);
            }
        }

        await _repositoryManager.SaveChangesAsync();

        return Success("تم حفظ أسعار الاستشارات بنجاح");
    }
}