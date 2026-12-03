using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace MyWatchMarketplace.BuyerWishlist.Infrastructure.Persistence;

public class BuyerWishlistDbContextInitialiser
{
    private readonly ILogger<BuyerWishlistDbContextInitialiser> _logger;
    private readonly BuyerWishlistDbContext _context;

    public BuyerWishlistDbContextInitialiser(
        ILogger<BuyerWishlistDbContextInitialiser> logger,
        BuyerWishlistDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            if (_context.Database.IsNpgsql())
            {
                var pending = await _context.Database.GetPendingMigrationsAsync();
                if (pending != null && pending.Any())
                {
                    await _context.Database.MigrateAsync();
                }

                await _context.Database.ExecuteSqlRawAsync(
                    @"ALTER TABLE ""WishlistItems"" ALTER COLUMN ""BuyerId"" TYPE integer USING (CASE WHEN (""BuyerId""::text) ~ '^[0-9]+$' THEN (""BuyerId""::text)::integer ELSE 1 END);
                      ALTER TABLE ""WishlistItems"" ADD COLUMN IF NOT EXISTS ""HasAvailabilityNotification"" boolean NOT NULL DEFAULT false;"
                );
            }

            await SeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the BuyerWishlist database.");
            throw;
        }
    }

    public Task SeedAsync()
    {
        return Task.CompletedTask;
    }
}
