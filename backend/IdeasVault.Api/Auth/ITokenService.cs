using IdeasVault.Api.Entities;

namespace IdeasVault.Api.Auth;

public interface ITokenService
{
  string CreateToken(User user);
}