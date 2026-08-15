using System.Net.Http.Json;

namespace LegalFlow.Infrastructure.PowerBI;

public class PowerBiService : IPowerBiService
{
    private readonly HttpClient _httpClient;
    private readonly PowerBISettings _settings;

    public PowerBiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _settings = configuration.GetSection("PowerBI").Get<PowerBISettings>() ?? new PowerBISettings();
    }

    public async Task<PowerBiEmbedConfig> GetEmbedConfigAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var accessToken = await GetAccessTokenAsync(cancellationToken);

        var report = await GetReportAsync(accessToken, cancellationToken);
        if (report == null)
            return null;

        var embedToken = await GenerateEmbedTokenAsync(accessToken, report.datasetId, userId, cancellationToken);

        return new PowerBiEmbedConfig
        {
            ReportId = _settings.ReportId,
            EmbedUrl = report.embedUrl,
            EmbedToken = embedToken,
            Expiration = DateTime.UtcNow.AddMinutes(60),
            DatasetId = report.datasetId
        };
    }

    private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        var url = $"https://login.microsoftonline.com/{_settings.TenantId}/oauth2/v2.0/token";

        var form = new Dictionary<string, string>
        {
            ["client_id"] = _settings.ClientId,
            ["client_secret"] = _settings.ClientSecret,
            ["scope"] = "https://analysis.windows.net/powerbi/api/.default",
            ["grant_type"] = "client_credentials"
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new FormUrlEncodedContent(form)
        };

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<AdalTokenResponse>();
        return json!.access_token;
    }

    private async Task<ReportInfo> GetReportAsync(string accessToken, CancellationToken cancellationToken)
    {
        var url = $"https://api.powerbi.com/v1.0/myorg/groups/{_settings.WorkspaceId}/reports/{_settings.ReportId}";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ReportInfo>();
    }

    private async Task<string> GenerateEmbedTokenAsync(string accessToken, string datasetId, Guid userId, CancellationToken cancellationToken)
    {
        var url = $"https://api.powerbi.com/v1.0/myorg/groups/{_settings.WorkspaceId}/reports/{_settings.ReportId}/GenerateToken";

        var body = new
        {
            accessLevel = "View",
            identities = new[]
            {
                new
                {
                    username = userId.ToString(),
                    roles = new[] { _settings.RlsRoleName },
                    datasets = new[] { datasetId },
                    customData = userId.ToString()
                }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(body)
        };
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<EmbedTokenResponse>();
        return json!.token;
    }

    private class AdalTokenResponse
    {
        public string access_token { get; set; }
    }

    private class ReportInfo
    {
        public string id { get; set; }
        public string embedUrl { get; set; }
        public string datasetId { get; set; }
    }

    private class EmbedTokenResponse
    {
        public string token { get; set; }
    }
}
