namespace TaskFlowPlus.Api.Auth;

public class JwtSettings
{
  public string Issuer { get; set; } = "TaskFlowPlus";
  public string Audience { get; set; } = "TaskFlowPlus";

  // Secret must be base64-encoded.
  public string Secret { get; set; } = string.Empty;

  public int ExpiresMinutes { get; set; } = 60;

  // Basic "login" credentials (for demo/basic auth requirements).
  public string Username { get; set; } = "admin";
  public string Password { get; set; } = "admin";
}

