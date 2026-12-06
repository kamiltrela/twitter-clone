namespace TwitterClone.Application.Abstractions.Persistence;

/// <summary>
/// Commits pending changes made through the repositories. Changes span two stores
/// (SQLite and MongoDB), so a commit is atomic per store, not across both.
/// </summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct = default);
}
