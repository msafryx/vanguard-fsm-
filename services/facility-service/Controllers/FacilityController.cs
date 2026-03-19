using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VanguardFSM.FacilityService.Controllers;

[ApiController]
[Route("api/facilities")]
public class FacilityController : ControllerBase
{
    [HttpGet]
    [Authorize]
    public IActionResult NotImplementedYet()
        => StatusCode(StatusCodes.Status501NotImplemented, new { message = "facility-service not implemented yet" });
}

