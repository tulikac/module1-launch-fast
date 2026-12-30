namespace Caldova.PartnerPortal.Services;

public sealed record CatalogInfo(string Version, string Agency, string Instance);

public sealed record CatalogItem(
    string Sku,
    string Name,
    string Category,
    string Summary,
    string Indication,
    bool IsNew);

public sealed record CatalogResponse(CatalogInfo Info, IReadOnlyList<CatalogItem> Items);

public sealed record CatalogResult(bool IsConfigured, string? BaseUrl, CatalogResponse? Data, string? Error);

/// <summary>
/// Calls the agency-built catalogue container. Its base URL comes from the CATALOG_URL app setting.
/// </summary>
public sealed class CatalogClient(HttpClient http, IConfiguration configuration, ILogger<CatalogClient> logger)
{
    public async Task<CatalogResult> GetCatalogAsync(CancellationToken cancellationToken)
    {
        var baseUrl = configuration["CATALOG_URL"]?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return new CatalogResult(false, null, null, null);
        }

        try
        {
            var data = await http.GetFromJsonAsync<CatalogResponse>($"{baseUrl}/api/catalog", cancellationToken);
            return new CatalogResult(true, baseUrl, data, data is null ? "The catalogue returned no data." : null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            logger.LogWarning(ex, "Catalogue call to {BaseUrl} failed", baseUrl);
            return new CatalogResult(true, baseUrl, null, "The product catalogue is not reachable right now.");
        }
    }
}
