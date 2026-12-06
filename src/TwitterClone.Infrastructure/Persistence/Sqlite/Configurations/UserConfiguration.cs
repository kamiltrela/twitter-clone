using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Users;

namespace TwitterClone.Infrastructure.Persistence.Sqlite.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("Users");
        b.HasKey(u => u.Id);
        b.Property(u => u.Id).ValueGeneratedNever();
        // NOCASE so "Alice" and "alice" are the same username.
        b.Property(u => u.Username).HasMaxLength(User.UsernameMaxLength).UseCollation("NOCASE").IsRequired();
        b.Property(u => u.Email).HasMaxLength(User.EmailMaxLength).UseCollation("NOCASE").IsRequired();
        b.Property(u => u.DisplayName).HasMaxLength(User.DisplayNameMaxLength).IsRequired();
        b.Property(u => u.Bio).HasMaxLength(User.BioMaxLength).IsRequired();
        b.Property(u => u.PasswordHash).IsRequired();
        b.HasIndex(u => u.Username).IsUnique();
        b.HasIndex(u => u.Email).IsUnique();
    }
}
