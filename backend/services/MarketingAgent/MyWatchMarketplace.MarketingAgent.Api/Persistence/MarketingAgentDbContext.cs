using Microsoft.EntityFrameworkCore;
using MyWatchMarketplace.MarketingAgent.Api.Entities;

namespace MyWatchMarketplace.MarketingAgent.Api.Persistence;

public class MarketingAgentDbContext : DbContext
{
    public MarketingAgentDbContext(DbContextOptions<MarketingAgentDbContext> options)
        : base(options)
    {
    }

    public DbSet<MarketingContent> MarketingContents => Set<MarketingContent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MarketingContent>(entity =>
        {
            entity.ToTable("MarketingContents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WatchBrand).HasMaxLength(100).IsRequired();
            entity.Property(e => e.WatchModel).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Platform).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ContentType).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Headline).HasMaxLength(250).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.HasIndex(e => new { e.SellerId, e.Status });
        });
    }
}
