using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Users;

namespace TwitterClone.Infrastructure.Persistence.Sqlite.Configurations;

internal sealed class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public void Configure(EntityTypeBuilder<Follow> b)
    {
        b.ToTable("Follows", t => t.HasCheckConstraint("CK_Follows_NotSelf", "FollowerId <> FolloweeId"));
        b.HasKey(f => new { f.FollowerId, f.FolloweeId });
        b.HasIndex(f => f.FolloweeId); // follower counts
        b.HasOne<User>().WithMany().HasForeignKey(f => f.FollowerId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<User>().WithMany().HasForeignKey(f => f.FolloweeId).OnDelete(DeleteBehavior.Cascade);
    }
}
