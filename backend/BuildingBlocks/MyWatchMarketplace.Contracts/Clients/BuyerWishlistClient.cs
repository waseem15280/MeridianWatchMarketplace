using Microsoft.Extensions.Logging;

namespace MyWatchMarketplace.Contracts.Clients;

public class BuyerWishlistClient : IBuyerWishlistClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BuyerWishlistClient> _logger;

    public BuyerWishlistClient(HttpClient httpClient, ILogger<BuyerWishlistClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> DeleteByListingAsync(int listingId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                $"/api/buyer-wishlist/by-listing/{listingId}",
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete wishlist entries for listing {ListingId}", listingId);
            return false;
        }
    }

    public async Task<bool> NotifyListingAvailableAsync(int listingId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsync(
                $"/api/buyer-wishlist/notify-available/{listingId}",
                null,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to notify wishlist buyers for listing {ListingId}", listingId);
            return false;
        }
    }
}
