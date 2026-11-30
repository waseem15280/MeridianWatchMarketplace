namespace MyWatchMarketplace.BuyerWishlist.Application.DTOs;

public record WishlistItemDto(
    int Id,
    int BuyerId,
    int ListingId,
    string? WatchBrand,
    string? WatchModel,
    decimal? PriceWhenAdded,
    string? Notes,
    string Priority,
    DateTimeOffset AddedAt,
    bool HasAvailabilityNotification = false
);

public record AddWishlistItemRequest(
    int? BuyerId,
    int ListingId,
    string? WatchBrand,
    string? WatchModel,
    decimal? PriceWhenAdded,
    string? Notes,
    string? Priority
);

public record UpdateWishlistNotesRequest(
    string? Notes,
    string? Priority
);
