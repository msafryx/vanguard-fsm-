using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VanguardFSM.BookingService.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingController : ControllerBase
{
    [HttpGet]
    [Authorize]
    public IActionResult NotImplementedYet()
        => StatusCode(StatusCodes.Status501NotImplemented, new { message = "booking-service not implemented yet" });
}

