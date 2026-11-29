namespace MyWatchMarketplace.CustomerOrders.Application.DTOs;

public record CustomerOrderDto(
    int Id,
    int ListingId,
    string WatchModel,
    string WatchBrand,
    string WatchReference,
    string WatchImage,
    string BuyerId,
    string BuyerName,
    string SellerId,
    string SellerName,
    decimal Price,
    decimal ShippingFee,
    decimal TotalAmount,
    string Status,
    string ShippingAddress,
    string PaymentMethod,
    string PaymentStatus,
    DateTimeOffset CreatedAt,
    string? TrackingNumber,
    bool HasReviewed
);

public record CreateCustomerOrderRequest(
    int ListingId,
    string WatchModel,
    string WatchBrand,
    string WatchReference,
    string WatchImage,
    string? BuyerId,
    string? BuyerName,
    string SellerId,
    string SellerName,
    decimal Price,
    decimal ShippingFee,
    string ShippingAddress,
    string? PaymentMethod
);

public record UpdateOrderStatusRequest(
    string Status,
    string? TrackingNumber
);
