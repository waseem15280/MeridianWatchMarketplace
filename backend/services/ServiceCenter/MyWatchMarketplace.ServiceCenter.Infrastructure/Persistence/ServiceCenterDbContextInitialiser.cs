using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MyWatchMarketplace.ServiceCenter.Infrastructure.Persistence;

public class ServiceCenterDbContextInitialiser
{
    private readonly ILogger<ServiceCenterDbContextInitialiser> _logger;
    private readonly ServiceCenterDbContext _context;

    public ServiceCenterDbContextInitialiser(
        ILogger<ServiceCenterDbContextInitialiser> logger,
        ServiceCenterDbContext context)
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
                await _context.Database.EnsureCreatedAsync();
                await _context.Database.ExecuteSqlRawAsync(
                    @"ALTER TABLE ""ServiceRequests"" ALTER COLUMN ""UserId"" TYPE integer USING (CASE WHEN (""UserId""::text) ~ '^[0-9]+$' THEN (""UserId""::text)::integer ELSE 1 END);
                      ALTER TABLE ""ServiceRequestAuditLogs"" ALTER COLUMN ""TriggeredByUserId"" TYPE integer USING (CASE WHEN (""TriggeredByUserId""::text) ~ '^[0-9]+$' THEN (""TriggeredByUserId""::text)::integer ELSE 1 END);"
                );
            }

            await SeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the ServiceCenter database.");
            throw;
        }
    }

    public Task SeedAsync()
    {
        return Task.CompletedTask;
    }
}
