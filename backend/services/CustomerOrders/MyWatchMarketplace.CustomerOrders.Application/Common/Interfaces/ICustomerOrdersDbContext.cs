using Microsoft.EntityFrameworkCore;
using MyWatchMarketplace.CustomerOrders.Domain.Entities;

namespace MyWatchMarketplace.CustomerOrders.Application.Common.Interfaces;

public interface ICustomerOrdersDbContext
{
    DbSet<CustomerOrder> CustomerOrders { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

