namespace MyWatchMarketplace.Contracts.Clients;

public interface IBuyerWishlistClient
{
    Task<bool> DeleteByListingAsync(int listingId, CancellationToken cancellationToken = default);
    Task<bool> NotifyListingAvailableAsync(int listingId, CancellationToken cancellationToken = default);
}
