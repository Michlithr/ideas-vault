using IdeasVault.Api.Data;
using IdeasVault.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace IdeasVault.Api.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
  public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
    => db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, ct);

  public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    => db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

  public void Add(User user) => db.Users.Add(user);
}