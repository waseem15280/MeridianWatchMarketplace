using Microsoft.EntityFrameworkCore;
using MyWatchMarketplace.BuyerWishlist.Application.DTOs;
using MyWatchMarketplace.BuyerWishlist.Domain.Entities;
using MyWatchMarketplace.BuyerWishlist.Domain.Enums;
using MyWatchMarketplace.BuyerWishlist.Infrastructure;
using MyWatchMarketplace.BuyerWishlist.Infrastructure.Persistence;
using MyWatchMarketplace.Contracts.Clients;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddBuyerWishlistInfrastructureServices(builder.Configuration);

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

// Initialize database in Development and Production
using (var scope = app.Services.CreateScope())
{
    var initialiser = scope.ServiceProvider
        .GetRequiredService<BuyerWishlistDbContextInitialiser>();

    try
    {
        await initialiser.InitialiseAsync();

        app.Logger.LogInformation(
            "BuyerWishlist database initialized successfully.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(
            ex,
            "Could not initialise BuyerWishlist database.");

        throw;
    }
}

app.UseHttpsRedirection();
var wishlistApi = app.MapGroup("/api/buyer-wishlist");

app.MapGet("/api/buyer-wishlist/health", () => Results.Ok(new { status = "Healthy", service = "BuyerWishlist" }))
   .WithName("BuyerWishlistHealth");

// 1. GET /api/buyer-wishlist?buyerId={buyerId}
wishlistApi.MapGet("/", async (int? buyerId, BuyerWishlistDbContext db) =>
{
    if (!buyerId.HasValue || buyerId.Value <= 0)
    {
        return Results.Ok(new List<WishlistItemDto>());
    }

    var items = await db.WishlistItems.AsNoTracking()
        .Where(w => w.BuyerId == buyerId.Value)
        .OrderByDescending(w => w.AddedAt)
        .Select(w => new WishlistItemDto(
            w.Id,
            w.BuyerId,
            w.ListingId,
            w.WatchBrand,
            w.WatchModel,
            w.PriceWhenAdded,
            w.Notes,
            w.Priority.ToString(),
            w.AddedAt,
            w.HasAvailabilityNotification
        )).ToListAsync();

    return Results.Ok(items);
});

// 2. GET /api/buyer-wishlist/check?buyerId={buyerId}&listingId={listingId}
wishlistApi.MapGet("/check", async (int? buyerId, int listingId, BuyerWishlistDbContext db) =>
{
    if (!buyerId.HasValue || buyerId.Value <= 0)
    {
        return Results.Ok(new { inWishlist = false });
    }

    var exists = await db.WishlistItems.AsNoTracking()
        .AnyAsync(w => w.BuyerId == buyerId.Value && w.ListingId == listingId);

    return Results.Ok(new { inWishlist = exists });
});

// 3. POST /api/buyer-wishlist - Add item to wishlist (INTER-SERVICE: BuyerWishlist -> Marketplace)
wishlistApi.MapPost("/", async (
    AddWishlistItemRequest request,
    BuyerWishlistDbContext db,
    IMarketplaceClient marketplaceClient) =>
{
    if (!request.BuyerId.HasValue || request.BuyerId.Value <= 0)
    {
        return Results.BadRequest(new { message = "Valid numeric BuyerId is required." });
    }
    var buyerId = request.BuyerId.Value;

    var existing = await db.WishlistItems
        .FirstOrDefaultAsync(w => w.BuyerId == buyerId && w.ListingId == request.ListingId);

    if (existing is not null)
    {
        return Results.Ok(new WishlistItemDto(
            existing.Id,
            existing.BuyerId,
            existing.ListingId,
            existing.WatchBrand,
            existing.WatchModel,
            existing.PriceWhenAdded,
            existing.Notes,
            existing.Priority.ToString(),
            existing.AddedAt,
            existing.HasAvailabilityNotification
        ));
    }

    var priority = Enum.TryParse<PriorityLevel>(request.Priority, true, out var parsedPriority)
        ? parsedPriority
        : PriorityLevel.Medium;

    var item = new WishlistItem
    {
        BuyerId = buyerId,
        ListingId = request.ListingId,
        WatchBrand = request.WatchBrand,
        WatchModel = request.WatchModel,
        PriceWhenAdded = request.PriceWhenAdded,
        Notes = request.Notes,
        Priority = priority,
        AddedAt = DateTimeOffset.UtcNow
    };

    db.WishlistItems.Add(item);
    await db.SaveChangesAsync();

    // Notify Marketplace to increment wishlist count
    await marketplaceClient.AdjustWishlistCountAsync(request.ListingId, 1);

    return Results.Created($"/api/buyer-wishlist/{item.Id}", new WishlistItemDto(
        item.Id,
        item.BuyerId,
        item.ListingId,
        item.WatchBrand,
        item.WatchModel,
        item.PriceWhenAdded,
        item.Notes,
        item.Priority.ToString(),
        item.AddedAt,
        item.HasAvailabilityNotification
    ));
});

// 4. DELETE /api/buyer-wishlist/{listingId:int}?buyerId={buyerId} (INTER-SERVICE: BuyerWishlist -> Marketplace)
wishlistApi.MapDelete("/{listingId:int}", async (
    int listingId,
    int? buyerId,
    BuyerWishlistDbContext db,
    IMarketplaceClient marketplaceClient) =>
{
    if (!buyerId.HasValue || buyerId.Value <= 0)
    {
        return Results.BadRequest(new { message = "Valid numeric BuyerId is required." });
    }

    var item = await db.WishlistItems
        .FirstOrDefaultAsync(w => w.BuyerId == buyerId.Value && w.ListingId == listingId);

    if (item is null) return Results.NotFound();

    db.WishlistItems.Remove(item);
    await db.SaveChangesAsync();

    // Notify Marketplace to decrement wishlist count
    await marketplaceClient.AdjustWishlistCountAsync(listingId, -1);

    return Results.NoContent();
});

// 5. DELETE /api/buyer-wishlist/clear?buyerId={buyerId}
wishlistApi.MapDelete("/clear", async (int? buyerId, BuyerWishlistDbContext db) =>
{
    if (!buyerId.HasValue || buyerId.Value <= 0)
    {
        return Results.BadRequest(new { message = "Valid numeric BuyerId is required." });
    }

    var items = await db.WishlistItems.Where(w => w.BuyerId == buyerId.Value).ToListAsync();

    db.WishlistItems.RemoveRange(items);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// 6. PUT /api/buyer-wishlist/{id:int}/notes
wishlistApi.MapPut("/{id:int}/notes", async (int id, UpdateWishlistNotesRequest request, BuyerWishlistDbContext db) =>
{
    var item = await db.WishlistItems.FirstOrDefaultAsync(w => w.Id == id);
    if (item is null) return Results.NotFound();

    if (request.Notes is not null) item.Notes = request.Notes;
    if (!string.IsNullOrWhiteSpace(request.Priority) && Enum.TryParse<PriorityLevel>(request.Priority, true, out var p))
    {
        item.Priority = p;
    }

    await db.SaveChangesAsync();
    return Results.Ok(item);
});

// 7. DELETE /api/buyer-wishlist/by-listing/{listingId:int} - Cascade delete when seller deletes a listing
wishlistApi.MapDelete("/by-listing/{listingId:int}", async (int listingId, BuyerWishlistDbContext db) =>
{
    var items = await db.WishlistItems.Where(w => w.ListingId == listingId).ToListAsync();
    if (items.Count > 0)
    {
        db.WishlistItems.RemoveRange(items);
        await db.SaveChangesAsync();
    }

    return Results.NoContent();
});

// 8. POST /api/buyer-wishlist/notify-available/{listingId:int} - Mark wishlist items as newly available
wishlistApi.MapPost("/notify-available/{listingId:int}", async (int listingId, BuyerWishlistDbContext db) =>
{
    var items = await db.WishlistItems.Where(w => w.ListingId == listingId).ToListAsync();
    foreach (var item in items)
    {
        item.HasAvailabilityNotification = true;
    }

    if (items.Count > 0)
    {
        await db.SaveChangesAsync();
    }

    return Results.Ok(new { notifiedCount = items.Count });
});

// 9. POST /api/buyer-wishlist/acknowledge?buyerId={buyerId} - Clear notification badge when buyer visits wishlist
wishlistApi.MapPost("/acknowledge", async (int? buyerId, BuyerWishlistDbContext db) =>
{
    if (!buyerId.HasValue || buyerId.Value <= 0)
    {
        return Results.BadRequest(new { message = "Valid numeric BuyerId is required." });
    }

    var items = await db.WishlistItems
        .Where(w => w.BuyerId == buyerId.Value && w.HasAvailabilityNotification)
        .ToListAsync();

    foreach (var item in items)
    {
        item.HasAvailabilityNotification = false;
    }

    if (items.Count > 0)
    {
        await db.SaveChangesAsync();
    }

    return Results.Ok(new { acknowledgedCount = items.Count });
});

app.Run();
