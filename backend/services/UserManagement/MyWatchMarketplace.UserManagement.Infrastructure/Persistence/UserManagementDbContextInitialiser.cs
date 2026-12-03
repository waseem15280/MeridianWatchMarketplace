using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MyWatchMarketplace.UserManagement.Domain.Entities;
using MyWatchMarketplace.UserManagement.Domain.Enums;
using MyWatchMarketplace.UserManagement.Infrastructure.Security;

namespace MyWatchMarketplace.UserManagement.Infrastructure.Persistence;

public class UserManagementDbContextInitialiser
{
    private readonly ILogger<UserManagementDbContextInitialiser> _logger;
    private readonly UserManagementDbContext _context;
    private readonly IConfiguration _configuration;

    public UserManagementDbContextInitialiser(
        ILogger<UserManagementDbContextInitialiser> logger,
        UserManagementDbContext context,
        IConfiguration configuration)
    {
        _logger = logger;
        _context = context;
        _configuration = configuration;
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
                    @"ALTER TABLE ""Accounts"" ADD COLUMN IF NOT EXISTS ""IsKycDone"" boolean NOT NULL DEFAULT false;"
                );
            }

            await SeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the UserManagement database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        if (await _context.Accounts.AnyAsync(a => a.Role == UserRole.Admin))
        {
            return;
        }

        var adminPassword = _configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            _logger.LogWarning("Seed:AdminPassword is not configured; skipping initial Admin account creation.");
            return;
        }

        var adminUsername = _configuration["Seed:AdminUsername"];
        if (string.IsNullOrWhiteSpace(adminUsername)) adminUsername = "admin";

        var adminEmail = _configuration["Seed:AdminEmail"];
        if (string.IsNullOrWhiteSpace(adminEmail)) adminEmail = "admin@thcwatches.com";

        var adminLogin = new UserLogin
        {
            Username = adminUsername.Trim(),
            Email = adminEmail.Trim(),
            PasswordHash = PasswordHasher.HashPassword(adminPassword),
            IsActive = true,
            LastLoginAt = DateTimeOffset.UtcNow,
            Accounts = new List<UserAccount>
            {
                new()
                {
                    Name = "THC Administrator",
                    Email = adminEmail.Trim(),
                    Role = UserRole.Admin,
                    Avatar = string.Empty,
                    Location = "Global",
                    MemberSince = DateTime.UtcNow.Year.ToString(),
                    VerifiedDealer = true,
                    Bio = "Platform administrator",
                    Rating = 5.0,
                    ReviewCount = 0,
                    TotalSalesCount = 0,
                    ResponseRate = "100%",
                    AvgShipTime = "N/A",
                    IsDefault = true
                }
            }
        };

        _context.Logins.Add(adminLogin);
        await _context.SaveChangesAsync();

        if (_context.Database.IsNpgsql())
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync("SELECT setval(pg_get_serial_sequence('\"Logins\"', 'Id'), (SELECT COALESCE(MAX(\"Id\"), 1) FROM \"Logins\"));");
                await _context.Database.ExecuteSqlRawAsync("SELECT setval(pg_get_serial_sequence('\"Accounts\"', 'Id'), (SELECT COALESCE(MAX(\"Id\"), 1) FROM \"Accounts\"));");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not reset Postgres sequences for UserManagement.");
            }
        }

        _logger.LogInformation("Bootstrapped initial Admin account ({Username}) into UserAccountDb.", adminLogin.Username);
    }
}
