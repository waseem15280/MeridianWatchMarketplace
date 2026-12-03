using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace MyWatchMarketplace.CustomerOrders.Infrastructure.Persistence;

public class CustomerOrdersDbContextInitialiser
{
    private readonly ILogger<CustomerOrdersDbContextInitialiser> _logger;
    private readonly CustomerOrdersDbContext _context;

    public CustomerOrdersDbContextInitialiser(
        ILogger<CustomerOrdersDbContextInitialiser> logger,
        CustomerOrdersDbContext context)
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
                    @"DROP TABLE IF EXISTS ""BuyerOffers"";
                      ALTER TABLE ""CustomerOrders"" ALTER COLUMN ""BuyerId"" TYPE integer USING (CASE WHEN (""BuyerId""::text) ~ '^[0-9]+$' THEN (""BuyerId""::text)::integer ELSE 4 END);
                      ALTER TABLE ""CustomerOrders"" ALTER COLUMN ""SellerId"" TYPE integer USING (CASE WHEN (""SellerId""::text) ~ '^[0-9]+$' THEN (""SellerId""::text)::integer ELSE 1 END);"
                );
            }

            await SeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the CustomerOrders database.");
            throw;
        }
    }

    public Task SeedAsync()
    {
        return Task.CompletedTask;
    }
}
