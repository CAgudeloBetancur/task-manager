using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
	// GET
	[HttpGet]
	public IActionResult Index()
	{
		return Ok("API is healthy");
	}
}