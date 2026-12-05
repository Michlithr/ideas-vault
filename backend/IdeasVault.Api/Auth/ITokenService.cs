using IdeasVault.Api.Entities;

namespace IdeasVault.Api.Auth;

public interface ITokenService
{
  IssuedToken CreateToken(User user);
}