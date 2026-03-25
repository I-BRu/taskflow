using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowPlus.Api.Controllers;

[ApiController]
[AllowAnonymous]
public class HealthController : ControllerBase
{
  [HttpGet("health")]
  public IActionResult Get() => Ok(new { status = "ok" });
}

