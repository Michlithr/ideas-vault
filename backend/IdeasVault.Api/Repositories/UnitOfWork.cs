using IdeasVault.Api.Data;

namespace IdeasVault.Api.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
  public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}