using System.Net.Http.Json;

namespace MyWatchMarketplace.MarketingAgent.Api.Services;

public record MarketplaceWatchSummary(
    int Id,
    string Brand,
    string Model,
    string? ReferenceNumber,
    decimal Price,
    string Condition,
    string Movement,
    int? Year,
    string? CaseSize,
    string? DialColor,
    string Status,
    string? Description,
    bool HasBox,
    bool HasPapers,
    int SellerId,
    string SellerName
);

public class MarketplaceInventoryClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MarketplaceInventoryClient> _logger;

    public MarketplaceInventoryClient(HttpClient httpClient, ILogger<MarketplaceInventoryClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<MarketplaceWatchSummary?> GetListingByIdAsync(int listingId, CancellationToken ct = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<MarketplaceWatchSummary>(
                $"/api/marketplace/listings/{listingId}", ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch listing {ListingId} from Marketplace API", listingId);
            return null;
        }
    }

    public async Task<List<MarketplaceWatchSummary>> GetAvailableHmtListingsAsync(CancellationToken ct = default)
    {
        try
        {
            var items = await _httpClient.GetFromJsonAsync<List<MarketplaceWatchSummary>>(
                "/api/marketplace/listings?brand=HMT", ct);

            return items?
                .Where(w => string.Equals(w.Status, "available", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(w.Status, "coming_soon", StringComparison.OrdinalIgnoreCase))
                .Take(10)
                .ToList() ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch HMT listings from Marketplace API");
            return [];
        }
    }
}
