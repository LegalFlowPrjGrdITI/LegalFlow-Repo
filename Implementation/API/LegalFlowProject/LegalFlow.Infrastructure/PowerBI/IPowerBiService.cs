namespace LegalFlow.Infrastructure.PowerBI;

public interface IPowerBiService
{
    Task<PowerBiEmbedConfig> GetEmbedConfigAsync(Guid userId, CancellationToken cancellationToken = default);
}
