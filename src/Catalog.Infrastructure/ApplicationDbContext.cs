using Catalog.Application.Abstractions.Data;
using Catalog.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure;

internal class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<CatalogBrand> CatalogBrand { get; set; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int result = await base.SaveChangesAsync(cancellationToken);
        return result;
    }
}
