using MyWatchMarketplace.SharedKernel.Common;

namespace MyWatchMarketplace.MarketingAgent.Api.Entities;

public class MarketingContent : BaseAuditableEntity<int>
{
    public int SellerId { get; set; }

    public int? ListingId { get; set; }

    public string WatchBrand { get; set; } = "HMT";

    public string WatchModel { get; set; } = string.Empty;

    public string Platform { get; set; } = "instagram";

    public string ContentType { get; set; } = "reel_script";

    public string Headline { get; set; } = string.Empty;

    public string Caption { get; set; } = string.Empty;

    public string Hashtags { get; set; } = string.Empty;

    public string CallToAction { get; set; } = string.Empty;

    public string? ImageIdea { get; set; }

    public string? ProductUrl { get; set; }

    public string Status { get; set; } = "Draft";

    public DateTimeOffset? ApprovedAt { get; set; }
}
