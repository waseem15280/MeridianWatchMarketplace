using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using MyWatchMarketplace.Contracts.DTOs;

namespace MyWatchMarketplace.Contracts.Clients;

public class SellerHubClient : ISellerHubClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SellerHubClient> _logger;

    public SellerHubClient(HttpClient httpClient, ILogger<SellerHubClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> IncrementSalesCountAsync(string sellerId, decimal amount, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"/api/seller-hub/sellers/{sellerId}/sales-notification",
                new SellerSaleNotificationRequest(sellerId, amount),
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to increment sales count for seller {SellerId}", sellerId);
            return false;
        }
    }
}
