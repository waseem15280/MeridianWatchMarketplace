using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace MyWatchMarketplace.marketplace.Infrastructure.Persistence;

public class MarketplaceDbContextInitialiser
{
    private readonly ILogger<MarketplaceDbContextInitialiser> _logger;
    private readonly MarketplaceDbContext _context;

    public MarketplaceDbContextInitialiser(
        ILogger<MarketplaceDbContextInitialiser> logger,
        MarketplaceDbContext context)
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
                    @"ALTER TABLE ""WatchListings"" ADD COLUMN IF NOT EXISTS ""SellerKycDone"" boolean NOT NULL DEFAULT false;
                      ALTER TABLE ""WatchListings"" ADD COLUMN IF NOT EXISTS ""SellerPhone"" character varying(50) NULL;
                      ALTER TABLE ""WatchListings"" ALTER COLUMN ""SellerId"" TYPE integer USING (CASE WHEN (""SellerId""::text) ~ '^[0-9]+$' THEN (""SellerId""::text)::integer ELSE 16 END);
                      UPDATE ""WatchListings"" SET ""Status"" = 'available' WHERE ""Status"" = 'active';"
                );
            }

            await SeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the Marketplace database.");
            throw;
        }
    }

    public Task SeedAsync()
    {
        return Task.CompletedTask;
    }
}

