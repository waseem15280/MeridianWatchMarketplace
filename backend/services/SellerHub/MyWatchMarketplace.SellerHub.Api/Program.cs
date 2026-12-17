using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using MyWatchMarketplace.Contracts.DTOs;
using MyWatchMarketplace.SellerHub.Api.Hubs;
using MyWatchMarketplace.SellerHub.Api.Services;
using MyWatchMarketplace.SellerHub.Application.Common.Interfaces;
using MyWatchMarketplace.SellerHub.Application.DTOs;
using MyWatchMarketplace.SellerHub.Domain.Common;
using MyWatchMarketplace.SellerHub.Domain.Entities;
using MyWatchMarketplace.SellerHub.Infrastructure;
using MyWatchMarketplace.SellerHub.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddHttpClient<ExpoPushService>();
builder.Services.AddSellerHubInfrastructureServices(builder.Configuration);

builder.Services.AddCors(options =>
{
    var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
        ?? ["http://localhost:3000"];
    options.AddPolicy("FrontendOnly", policy =>
    {
        policy.WithOrigins(origins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("FrontendOnly");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var initialiser = scope.ServiceProvider.GetRequiredService<SellerHubDbContextInitialiser>();
    try
    {
        await initialiser.InitialiseAsync();

        app.Logger.LogInformation(
            "SellerHub database initialized successfully.");
    }
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Could not initialise SellerHub database. Ensure PostgreSQL Docker is running.");
}
}

app.UseHttpsRedirection();
var sellerApi = app.MapGroup("/api/seller-hub");

app.MapGet("/api/seller-hub/health", () => Results.Ok(new { status = "Healthy", service = "SellerHub" }))
   .WithName("SellerHubHealth");

// 1. GET /api/seller-hub/profiles
sellerApi.MapGet("/profiles", async (SellerHubDbContext db) =>
{
    var profiles = await db.SellerProfiles.AsNoTracking()
        .Select(p => new SellerProfileDto(
            p.Id,
            p.Name,
            p.Email,
            p.Avatar,
            p.Location,
            p.MemberSince,
            p.VerifiedDealer,
            p.Bio,
            p.Rating,
            p.ReviewCount,
            p.TotalSalesCount,
            p.ResponseRate,
            p.AvgShipTime,
            p.Phone,
            p.IsKycDone
        )).ToListAsync();

    return Results.Ok(profiles);
});

// 2. GET /api/seller-hub/profiles/{userId:int}
sellerApi.MapGet("/profiles/{userId:int}", async (int userId, SellerHubDbContext db) =>
{
    var p = await db.SellerProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
    if (p is null) return Results.NotFound(new { message = $"Profile {userId} not found." });

    return Results.Ok(new SellerProfileDto(
        p.Id,
        p.Name,
        p.Email,
        p.Avatar,
        p.Location,
        p.MemberSince,
        p.VerifiedDealer,
        p.Bio,
        p.Rating,
        p.ReviewCount,
        p.TotalSalesCount,
        p.ResponseRate,
        p.AvgShipTime,
        p.Phone,
        p.IsKycDone
    ));
});

// 3. PUT /api/seller-hub/profiles/{userId:int}
sellerApi.MapPut("/profiles/{userId:int}", async (int userId, UpdateSellerProfileRequest request, SellerHubDbContext db) =>
{
    var p = await db.SellerProfiles.FirstOrDefaultAsync(x => x.Id == userId);
    if (p is null) return Results.NotFound();

    if (!string.IsNullOrWhiteSpace(request.Name)) p.Name = request.Name;
    if (!string.IsNullOrWhiteSpace(request.Email)) p.Email = request.Email;
    if (!string.IsNullOrWhiteSpace(request.Avatar)) p.Avatar = request.Avatar;
    if (!string.IsNullOrWhiteSpace(request.Location)) p.Location = request.Location;
    if (!string.IsNullOrWhiteSpace(request.Bio)) p.Bio = request.Bio;
    if (request.Phone is not null) p.Phone = request.Phone;
    if (request.IsKycDone.HasValue) p.IsKycDone = request.IsKycDone.Value;
    if (!string.IsNullOrWhiteSpace(request.ResponseRate)) p.ResponseRate = request.ResponseRate;
    if (!string.IsNullOrWhiteSpace(request.AvgShipTime)) p.AvgShipTime = request.AvgShipTime;

    await db.SaveChangesAsync();
    return Results.Ok(p);
});

// 4. GET /api/seller-hub/reviews?sellerId={sellerId}
sellerApi.MapGet("/reviews", async (int? sellerId, SellerHubDbContext db) =>
{
    var query = db.SellerReviews.AsNoTracking().AsQueryable();

    if (sellerId.HasValue && sellerId.Value > 0)
    {
        query = query.Where(r => r.SellerId == sellerId.Value);
    }

    var reviews = await query.OrderByDescending(r => r.Date)
        .Select(r => new SellerReviewDto(
            r.Id,
            r.SellerId,
            r.BuyerId,
            r.BuyerName,
            r.BuyerAvatar,
            r.Rating,
            r.SubRatings,
            r.Comment,
            r.WatchModel,
            r.WatchReference,
            r.Date,
            r.VerifiedPurchase,
            r.SellerReply
        )).ToListAsync();

    return Results.Ok(reviews);
});

// 5. POST /api/seller-hub/reviews - Leave a review & recompute aggregate
sellerApi.MapPost("/reviews", async (CreateSellerReviewRequest request, SellerHubDbContext db) =>
{
    var review = new SellerReview
    {
        SellerId = request.SellerId,
        BuyerId = request.BuyerId,
        BuyerName = request.BuyerName,
        BuyerAvatar = request.BuyerAvatar,
        Rating = request.Rating,
        SubRatings = request.SubRatings ?? new ReviewSubRatings { Accuracy = request.Rating, Communication = request.Rating, Shipping = request.Rating, Authenticity = request.Rating },
        Comment = request.Comment,
        WatchModel = request.WatchModel,
        WatchReference = request.WatchReference,
        Date = DateTimeOffset.UtcNow.ToString("MMMM yyyy"),
        VerifiedPurchase = request.VerifiedPurchase
    };

    db.SellerReviews.Add(review);
    await db.SaveChangesAsync();

    // Recompute seller rating
    var seller = await db.SellerProfiles.FirstOrDefaultAsync(p => p.Id == request.SellerId);
    if (seller is not null)
    {
        var allRatings = await db.SellerReviews.Where(r => r.SellerId == request.SellerId).Select(r => r.Rating).ToListAsync();
        seller.Rating = Math.Round(allRatings.Average(), 2);
        seller.ReviewCount = allRatings.Count;
        await db.SaveChangesAsync();
    }

    return Results.Created($"/api/seller-hub/reviews/{review.Id}", review);
});

// 6. POST /api/seller-hub/reviews/{reviewId:int}/reply
sellerApi.MapPost("/reviews/{reviewId:int}/reply", async (int reviewId, ReviewReplyRequest request, SellerHubDbContext db) =>
{
    var review = await db.SellerReviews.FirstOrDefaultAsync(r => r.Id == reviewId);
    if (review is null) return Results.NotFound();

    review.SellerReply = request.SellerReply;
    await db.SaveChangesAsync();
    return Results.Ok(review);
});

// 7. POST /api/seller-hub/sales-count (INTER-SERVICE: Called by CustomerOrders when order is completed)
sellerApi.MapPost("/sales-count", async (SellerSaleNotificationRequest request, SellerHubDbContext db) =>
{
    var seller = await db.SellerProfiles.FirstOrDefaultAsync(p => p.Id == request.SellerId);
    if (seller is not null)
    {
        seller.TotalSalesCount++;
        await db.SaveChangesAsync();
    }
    return Results.Ok(new { success = true });
});

app.MapHub<ChatHub>("/hubs/chat");

var chatApi = app.MapGroup("/api/chat");

chatApi.MapPost("/messages", async (ChatMessageDto message, IHubContext<ChatHub> hubContext, ExpoPushService expoPushService) =>
{
    ChatStore.AddMessage(message);

    await hubContext.Clients.Group(message.ConversationId).SendAsync("ReceiveMessage", message);

    if (string.Equals(message.Sender, "buyer", StringComparison.OrdinalIgnoreCase))
    {
        var notif = new MobileNotificationDto(
            Id: "notif-" + Guid.NewGuid().ToString("N")[..8],
            ConversationId: message.ConversationId,
            ListingId: message.ListingId,
            WatchModel: message.WatchModel ?? "Luxury Watch",
            WatchBrand: message.WatchBrand ?? "THC",
            WatchImage: message.ImageUrl ?? "",
            Price: message.Price ?? 0m,
            BuyerId: message.BuyerId,
            BuyerName: message.BuyerName,
            MessageText: message.Text,
            Timestamp: DateTimeOffset.UtcNow,
            IsRead: false
        );
        await hubContext.Clients.Group($"seller-{message.SellerId}").SendAsync("NewInquiryAlert", notif);
        _ = expoPushService.SendBuyerInquiryPushAsync(message);
    }

    return Results.Ok(message);
});

chatApi.MapPost("/push-tokens", async (PushTokenRegistrationDto dto, ISellerHubDbContext db, CancellationToken ct) =>
{
    if (dto.SellerId <= 0 || string.IsNullOrWhiteSpace(dto.ExpoPushToken))
    {
        return Results.BadRequest(new { error = "SellerId and ExpoPushToken are required." });
    }

    var tokenValue = dto.ExpoPushToken.Trim();
    var platform = string.IsNullOrWhiteSpace(dto.Platform) ? "android" : dto.Platform.Trim();

    var existing = await db.SellerPushTokens
        .FirstOrDefaultAsync(t => t.SellerId == dto.SellerId && t.ExpoPushToken == tokenValue, ct);

    if (existing is null)
    {
        db.SellerPushTokens.Add(new SellerPushToken
        {
            SellerId = dto.SellerId,
            ExpoPushToken = tokenValue,
            Platform = platform,
            UpdatedAt = DateTimeOffset.UtcNow
        });
    }
    else
    {
        existing.Platform = platform;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
    }

    await db.SaveChangesAsync(ct);
    return Results.Ok(new { registered = true });
});

chatApi.MapDelete("/push-tokens", async (int sellerId, string expoPushToken, ISellerHubDbContext db, CancellationToken ct) =>
{
    if (sellerId <= 0 || string.IsNullOrWhiteSpace(expoPushToken))
    {
        return Results.BadRequest(new { error = "sellerId and expoPushToken are required." });
    }

    var tokenValue = expoPushToken.Trim();
    var existing = await db.SellerPushTokens
        .Where(t => t.SellerId == sellerId && t.ExpoPushToken == tokenValue)
        .ToListAsync(ct);

    if (existing.Count > 0)
    {
        db.SellerPushTokens.RemoveRange(existing);
        await db.SaveChangesAsync(ct);
    }

    return Results.Ok(new { removed = existing.Count });
});

chatApi.MapGet("/messages", (string? conversationId, int? listingId, int? buyerId) =>
{
    var messages = ChatStore.GetMessages(conversationId, listingId, buyerId);
    return Results.Ok(messages);
});

chatApi.MapGet("/conversations", (int sellerId) =>
{
    var conversations = ChatStore.GetConversationsForSeller(sellerId);
    return Results.Ok(conversations);
});

chatApi.MapGet("/notifications", (int sellerId) =>
{
    var notifications = ChatStore.GetNotificationsForSeller(sellerId);
    return Results.Ok(notifications);
});

chatApi.MapPost("/notifications/{id}/read", (string id) =>
{
    ChatStore.MarkNotificationRead(id);
    return Results.Ok(new { success = true });
});

chatApi.MapPost("/conversations/{conversationId}/read", (string conversationId, string? reader) =>
{
    ChatStore.MarkConversationRead(conversationId, reader);
    return Results.Ok(new { success = true });
});

chatApi.MapPost("/messages/sync", (List<ChatMessageDto> messages) =>
{
    ChatStore.SyncMessages(messages);
    return Results.Ok(new { synced = messages.Count });
});

chatApi.MapDelete("/conversations/{conversationId}", (string conversationId) =>
{
    ChatStore.DeleteConversations(new[] { conversationId });
    return Results.Ok(new { deleted = 1 });
});

chatApi.MapPost("/conversations/delete", (List<string> conversationIds) =>
{
    ChatStore.DeleteConversations(conversationIds);
    return Results.Ok(new { deleted = conversationIds.Count });
});

app.Run();

public record PushTokenRegistrationDto(int SellerId, string ExpoPushToken, string? Platform);
