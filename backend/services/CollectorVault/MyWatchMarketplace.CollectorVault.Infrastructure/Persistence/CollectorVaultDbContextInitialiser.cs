using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace MyWatchMarketplace.CollectorVault.Infrastructure.Persistence;

public class CollectorVaultDbContextInitialiser
{
    private readonly ILogger<CollectorVaultDbContextInitialiser> _logger;
    private readonly CollectorVaultDbContext _context;

    public CollectorVaultDbContextInitialiser(
        ILogger<CollectorVaultDbContextInitialiser> logger,
        CollectorVaultDbContext context)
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
                    @"ALTER TABLE ""VaultWatches"" ALTER COLUMN ""UserId"" TYPE integer USING (CASE WHEN (""UserId""::text) ~ '^[0-9]+$' THEN (""UserId""::text)::integer ELSE 1 END);"
                );
            }

            await SeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the CollectorVault database.");
            throw;
        }
    }

    public Task SeedAsync()
    {
        return Task.CompletedTask;
    }
}
