using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using TwitterClone.Domain.Tweets;

namespace TwitterClone.Infrastructure.Persistence.Mongo;

/// <summary>Document store (MongoDB via the EF Core provider): tweets and likes.</summary>
public sealed class TweetsDbContext : DbContext
{
    public TweetsDbContext(DbContextOptions<TweetsDbContext> options) : base(options)
    {
        // The provider wraps SaveChanges in a transaction by default, which needs a replica set.
        // Turn that off so a plain standalone mongod works for local development.
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
    }

    public DbSet<Tweet> Tweets => Set<Tweet>();
    public DbSet<Like> Likes => Set<Like>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tweet>(b =>
        {
            b.ToCollection("tweets");
            b.HasKey(t => t.Id);
            b.Property(t => t.Id).ValueGeneratedNever();
            b.HasIndex(t => new { t.AuthorId, t.CreatedAt });
        });

        modelBuilder.Entity<Like>(b =>
        {
            b.ToCollection("likes");
            b.HasKey(l => l.Id);
            b.Property(l => l.Id).ValueGeneratedNever();
            b.HasIndex(l => new { l.TweetId, l.UserId }).IsUnique();
            b.HasIndex(l => l.UserId);
        });
    }
}
