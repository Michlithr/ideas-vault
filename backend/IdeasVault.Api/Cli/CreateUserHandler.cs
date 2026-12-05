using IdeasVault.Api.Infrastructure.Data;
using IdeasVault.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdeasVault.Api.Cli;

public abstract record CreateUserResult
{
  public sealed record Created(Guid HouseholdId) : CreateUserResult;
  public sealed record UserAlreadyExists : CreateUserResult;
  public sealed record HouseholdNotFound : CreateUserResult;
}

public sealed class CreateUserHandler(
  AppDbContext db,
  IPasswordHasher<User> hasher)
{
  public async Task<CreateUserResult> HandleAsync(
    CreateUserArgs args, string password, CancellationToken ct = default)
  {
    if (await db.Users.AnyAsync(u => u.Username == args.Username, ct))
      return new CreateUserResult.UserAlreadyExists();

    var householdId = await ResolveHouseholdIdAsync(args, ct);
    if (householdId is null)
      return new CreateUserResult.HouseholdNotFound();

    db.Users.Add(BuildUser(args.Username, password, householdId.Value));
    await db.SaveChangesAsync(ct);
    return new CreateUserResult.Created(householdId.Value);
  }

  // Joins the given household, or creates a new one when none is given.
  private async Task<Guid?> ResolveHouseholdIdAsync(CreateUserArgs args, CancellationToken ct)
  {
    if (args.HouseholdId is { } id)
      return await db.Households.AnyAsync(h => h.Id == id, ct) ? id : null;

    var household = new Household { Name = $"{args.Username}'s household" };
    db.Households.Add(household);
    return household.Id;
  }

  private User BuildUser(string username, string password, Guid householdId)
  {
    var user = new User
    {
      Username = username,
      PasswordHash = string.Empty,
      HouseholdId = householdId,
    };
    user.PasswordHash = hasher.HashPassword(user, password);
    return user;
  }
}
