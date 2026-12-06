using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Infrastructure.Persistence.Mongo;
using TwitterClone.Infrastructure.Persistence.Sqlite;

namespace TwitterClone.Infrastructure.Persistence;

/// <summary>Saves whichever of the two contexts has pending changes.</summary>
internal sealed class UnitOfWork(SocialGraphDbContext sql, TweetsDbContext mongo) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        if (sql.ChangeTracker.HasChanges()) await sql.SaveChangesAsync(ct);
        if (mongo.ChangeTracker.HasChanges()) await mongo.SaveChangesAsync(ct);
    }
}
