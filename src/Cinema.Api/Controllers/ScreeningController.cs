using Cinema.Api.Contracts.Screenings;
using Cinema.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ScreeningController : ControllerBase
{
    private IScreeningService _screeningService;


    [HttpPost(Name = "ScheduleScreening")]
    public async Task<ActionResult<ScheduleScreeningResponse>> ScheduleScreening(ScheduleScreeningRequest request)
    {
        // Implementation for scheduling a screening
        return Ok();
    }

    [HttpGet(Name = "GetScreenings")]
    public IActionResult GetScreenings(
        [FromQuery] int auditoriumId,
        [FromQuery] DateTime dateTime)
    {
        // Implementation for retrieving screenings based on auditoriumId and dateTime
        return Ok();
    }

    [HttpGet("{screeningId}", Name = "GetScreeningById")]
    public IActionResult GetScreeningById(int screeningId)
    {
        // Implementation for retrieving a specific screening by ID
        return Ok();
    }

    [HttpDelete("{screeningId}", Name = "CancelScreening")]
    public IActionResult CancelScreening(int screeningId)
    {
        // Implementation for canceling a specific screening by ID
        return Ok();
    }

    [HttpPatch("{screeningId}", Name = "UpdateScreening")]
    public IActionResult UpdateScreening(int screeningId, [FromBody] UpdateScreeningRequest request)
    {
        // Implementation for updating a specific screening by ID
        return Ok();
    }

    [HttpPost("{screeningId}/tickets", Name = "SellTicket")]
    public IActionResult SellTickets(int screeningId, [FromQuery] int quantity)
    {
        // Implementation for selling tickets for a specific screening
        return Ok();
    }
}