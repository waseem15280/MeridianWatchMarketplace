using MyWatchMarketplace.Contracts.DTOs;

namespace MyWatchMarketplace.Contracts.Clients;

public interface ISellerHubClient
{
    Task<bool> IncrementSalesCountAsync(string sellerId, decimal amount, CancellationToken cancellationToken = default);
}
