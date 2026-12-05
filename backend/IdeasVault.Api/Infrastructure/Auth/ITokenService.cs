using IdeasVault.Api.Entities;

namespace IdeasVault.Api.Infrastructure.Auth;

public interface ITokenService
{
  IssuedToken CreateToken(User user);
}