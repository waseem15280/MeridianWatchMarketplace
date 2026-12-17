using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MyWatchMarketplace.SellerHub.Application.Common.Interfaces;
using MyWatchMarketplace.SellerHub.Application.DTOs;

namespace MyWatchMarketplace.SellerHub.Api.Services;

public class ExpoPushService
{
    private const string ExpoPushEndpoint = "https://exp.host/--/api/v2/push/send";
    private static readonly TimeSpan DedupeWindow = TimeSpan.FromSeconds(30);

    private readonly HttpClient _httpClient;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpoPushService> _logger;
    private readonly ConcurrentDictionary<string, DateTimeOffset> _recentMessageIds = new();

    public ExpoPushService(
        HttpClient httpClient,
        IServiceScopeFactory scopeFactory,
        ILogger<ExpoPushService> logger)
    {
        _httpClient = httpClient;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task SendBuyerInquiryPushAsync(ChatMessageDto message, CancellationToken cancellationToken = default)
    {
        if (!string.Equals(message.Sender, "buyer", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(message.Id) && !TryMarkAsRecentlyPushed(message.Id))
        {
            return;
        }

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ISellerHubDbContext>();

            var tokens = await db.SellerPushTokens
                .Where(t => t.SellerId == message.SellerId)
                .ToListAsync(cancellationToken);

            if (tokens.Count == 0)
            {
                return;
            }

            var buyerName = string.IsNullOrWhiteSpace(message.BuyerName) ? "Buyer" : message.BuyerName.Trim();
            var watchBrand = string.IsNullOrWhiteSpace(message.WatchBrand) ? "THC" : message.WatchBrand.Trim();
            var watchModel = string.IsNullOrWhiteSpace(message.WatchModel) ? "Luxury Watch" : message.WatchModel.Trim();
            var bodyText = string.IsNullOrWhiteSpace(message.Text) ? "New buyer inquiry" : message.Text;

            var payloads = tokens.Select(t => new
            {
                to = t.ExpoPushToken,
                sound = "default",
                priority = "high",
                channelId = "seller-inquiries-v2",
                title = $"{buyerName} • {watchBrand} {watchModel}",
                body = bodyText,
                data = new
                {
                    conversationId = message.ConversationId,
                    listingId = message.ListingId,
                    sellerId = message.SellerId
                }
            }).ToList();

            using var request = new HttpRequestMessage(HttpMethod.Post, ExpoPushEndpoint);
            request.Headers.Accept.ParseAdd("application/json");
            request.Content = JsonContent.Create(payloads);

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Expo push API returned {StatusCode}: {Body}", (int)response.StatusCode, responseJson);
                return;
            }

            await PruneUnregisteredTokensAsync(db, tokens, responseJson, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to dispatch Expo push notification for seller {SellerId}", message.SellerId);
        }
    }

    private bool TryMarkAsRecentlyPushed(string messageId)
    {
        var now = DateTimeOffset.UtcNow;

        if (_recentMessageIds.Count > 500)
        {
            foreach (var entry in _recentMessageIds)
            {
                if (now - entry.Value > DedupeWindow)
                {
                    _recentMessageIds.TryRemove(entry.Key, out _);
                }
            }
        }

        if (_recentMessageIds.TryGetValue(messageId, out var existing) && now - existing <= DedupeWindow)
        {
            return false;
        }

        _recentMessageIds[messageId] = now;
        return true;
    }

    private async Task PruneUnregisteredTokensAsync(
        ISellerHubDbContext db,
        List<Domain.Entities.SellerPushToken> sentTokens,
        string responseJson,
        CancellationToken cancellationToken)
    {
        try
        {
            using var doc = JsonDocument.Parse(responseJson);
            if (!doc.RootElement.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            var toRemove = new List<Domain.Entities.SellerPushToken>();
            var index = 0;
            foreach (var ticket in dataArray.EnumerateArray())
            {
                if (index >= sentTokens.Count)
                {
                    break;
                }

                if (ticket.TryGetProperty("status", out var statusProp) &&
                    string.Equals(statusProp.GetString(), "error", StringComparison.OrdinalIgnoreCase) &&
                    ticket.TryGetProperty("details", out var detailsProp) &&
                    detailsProp.TryGetProperty("error", out var errorProp) &&
                    string.Equals(errorProp.GetString(), "DeviceNotRegistered", StringComparison.OrdinalIgnoreCase))
                {
                    toRemove.Add(sentTokens[index]);
                }

                index++;
            }

            if (toRemove.Count > 0)
            {
                db.SellerPushTokens.RemoveRange(toRemove);
                await db.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Removed {Count} unregistered Expo push token(s).", toRemove.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Could not parse Expo push ticket response for token pruning.");
        }
    }
}
