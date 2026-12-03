using IdeasVault.Api.Entities;

namespace IdeasVault.Api.Repositories;

public interface IHouseholdRepository
{
  void Add(Household household);
  Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
}