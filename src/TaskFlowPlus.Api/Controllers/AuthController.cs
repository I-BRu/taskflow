using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskFlowPlus.Api.Auth;

namespace TaskFlowPlus.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
  private readonly JwtSettings _jwtSettings;

  public AuthController(IOptions<JwtSettings> jwtSettings)
  {
    _jwtSettings = jwtSettings.Value;
  }

  [HttpPost("login")]
  [AllowAnonymous]
  public ActionResult<TokenResponse> Login([FromBody] LoginRequest request)
  {
    if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    {
      return Unauthorized("Username and password are required.");
    }

    if (!string.Equals(request.Username, _jwtSettings.Username, StringComparison.Ordinal) ||
        !string.Equals(request.Password, _jwtSettings.Password, StringComparison.Ordinal))
    {
      return Unauthorized("Invalid credentials.");
    }

    if (string.IsNullOrWhiteSpace(_jwtSettings.Secret))
    {
      throw new InvalidOperationException("JWT secret is missing.");
    }

    var key = new SymmetricSecurityKey(Convert.FromBase64String(_jwtSettings.Secret));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresMinutes);
    var claims = new List<Claim>
    {
      new(JwtRegisteredClaimNames.Sub, request.Username),
      new(JwtRegisteredClaimNames.UniqueName, request.Username)
    };

    var token = new JwtSecurityToken(
      issuer: _jwtSettings.Issuer,
      audience: _jwtSettings.Audience,
      claims: claims,
      expires: expiresAt,
      signingCredentials: creds);

    var encoded = new JwtSecurityTokenHandler().WriteToken(token);
    return Ok(new TokenResponse { AccessToken = encoded, ExpiresAt = expiresAt });
  }
}

