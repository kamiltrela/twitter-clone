using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Abstractions.Security;

public interface IPasswordHasher
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}
