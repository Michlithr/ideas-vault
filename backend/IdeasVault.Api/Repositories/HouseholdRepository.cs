using IdeasVault.Api.Data;
using IdeasVault.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace IdeasVault.Api.Repositories;

public class HouseholdRepository(AppDbContext db) : IHouseholdRepository
{
  public void Add(Household household) => db.Households.Add(household);

  public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
    => db.Households.AnyAsync(h => h.Id == id, ct);
}