using System.Diagnostics;
using IdeasVault.Api.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace IdeasVault.Api.Features.Auth;

[ApiController]
[Route("auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
  [AllowAnonymous]
  [EnableRateLimiting(RateLimitPolicies.Login)]
  [HttpPost("login")]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
  {
    var result = await auth.LoginAsync(request, ct);

    return result switch
    {
      LoginResult.Success success => Ok(success.Response),
      LoginResult.InvalidCredentials => Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid username or password"),
      _ => throw new UnreachableException()
    };
  }

  [HttpPost("change-password")]
  [EnableRateLimiting(RateLimitPolicies.Login)]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
  public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken ct)
  {
    var result = await auth.ChangePasswordAsync(request, ct);

    return result switch
    {
      ChangePasswordResult.Changed => NoContent(),
      ChangePasswordResult.InvalidCurrentPassword => Problem(statusCode: StatusCodes.Status400BadRequest, title: "Current password is incorrect."),
      ChangePasswordResult.UserNotFound => Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Session is no longer valid"),
      _ => throw new UnreachableException()
    };
  }
}