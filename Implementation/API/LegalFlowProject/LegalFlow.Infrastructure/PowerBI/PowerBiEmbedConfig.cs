namespace LegalFlow.Infrastructure.PowerBI;

public class PowerBiEmbedConfig
{
    public string ReportId { get; set; }
    public string EmbedUrl { get; set; }
    public string EmbedToken { get; set; }
    public DateTime Expiration { get; set; }
    public string DatasetId { get; set; }
}
