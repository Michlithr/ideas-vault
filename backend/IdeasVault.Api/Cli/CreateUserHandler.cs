using IdeasVault.Api.Entities;
using IdeasVault.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace IdeasVault.Api.Cli;

public abstract record CreateUserResult
{
  public sealed record Created(Guid HouseholdId) : CreateUserResult;
  public sealed record UserAlreadyExists : CreateUserResult;
  public sealed record HouseholdNotFound : CreateUserResult;
}

public sealed class CreateUserHandler(
  IUserRepository users,
  IHouseholdRepository households,
  IPasswordHasher<User> hasher,
  IUnitOfWork unitOfWork)
{
  public async Task<CreateUserResult> HandleAsync(
    CreateUserArgs args, string password, CancellationToken ct = default)
  {
    if (await users.GetByUsernameAsync(args.Username, ct) is not null)
      return new CreateUserResult.UserAlreadyExists();

    var householdId = await ResolveHouseholdIdAsync(args, ct);
    if (householdId is null)
      return new CreateUserResult.HouseholdNotFound();

    users.Add(BuildUser(args.Username, password, householdId.Value));
    await unitOfWork.SaveChangesAsync(ct); // household (if new) + user in one transaction
    return new CreateUserResult.Created(householdId.Value);
  }

  // Joins the given household, or creates a new one when none is given.
  private async Task<Guid?> ResolveHouseholdIdAsync(CreateUserArgs args, CancellationToken ct)
  {
    if (args.HouseholdId is { } id)
      return await households.ExistsAsync(id, ct) ? id : null;

    var household = new Household { Name = $"{args.Username}'s household" };
    households.Add(household);
    return household.Id;
  }

  private User BuildUser(string username, string password, Guid householdId)
  {
    var user = new User
    {
      Username = username,
      PasswordHash = string.Empty, // placeholder, the hasher needs the user instance
      HouseholdId = householdId,
    };
    user.PasswordHash = hasher.HashPassword(user, password);
    return user;
  }
}
