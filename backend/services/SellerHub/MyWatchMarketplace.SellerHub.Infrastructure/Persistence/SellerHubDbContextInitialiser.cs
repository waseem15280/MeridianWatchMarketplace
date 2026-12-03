using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace MyWatchMarketplace.SellerHub.Infrastructure.Persistence;

public class SellerHubDbContextInitialiser
{
    private readonly ILogger<SellerHubDbContextInitialiser> _logger;
    private readonly SellerHubDbContext _context;

    public SellerHubDbContextInitialiser(
        ILogger<SellerHubDbContextInitialiser> logger,
        SellerHubDbContext context)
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
                    @"ALTER TABLE ""SellerProfiles"" ADD COLUMN IF NOT EXISTS ""IsKycDone"" boolean NOT NULL DEFAULT false;
                      DROP TABLE IF EXISTS ""SellerOfferNegotiations"";
                      ALTER TABLE ""SellerReviews"" ALTER COLUMN ""SellerId"" TYPE integer USING (CASE WHEN (""SellerId""::text) ~ '^[0-9]+$' THEN (""SellerId""::text)::integer ELSE 1 END);
                      ALTER TABLE ""SellerReviews"" ALTER COLUMN ""BuyerId"" TYPE integer USING (CASE WHEN (""BuyerId""::text) ~ '^[0-9]+$' THEN (""BuyerId""::text)::integer ELSE 4 END);"
                );
            }

            await SeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the SellerHub database.");
            throw;
        }
    }

    public Task SeedAsync()
    {
        return Task.CompletedTask;
    }
}
