using MyWatchMarketplace.SharedKernel.Common;

namespace MyWatchMarketplace.SellerHub.Domain.Entities;

public class SellerPushToken : BaseAuditableEntity<int>
{
    public int SellerId { get; set; }

    public string ExpoPushToken { get; set; } = string.Empty;

    public string Platform { get; set; } = "android";

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
