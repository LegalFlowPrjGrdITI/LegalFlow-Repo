public interface ISpecializationRepository
{
    Task<List<Specialization>> GetAllAsync(
        CancellationToken cancellationToken = default);
}