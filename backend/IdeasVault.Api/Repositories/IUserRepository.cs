using IdeasVault.Api.Entities;

namespace IdeasVault.Api.Repositories;

public interface IUserRepository
{
  Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
  Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
  void Add(User user);
}