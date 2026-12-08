using Cinema.Api.Contracts.Screenings;
using Cinema.Application.Contracts.Screenings;
using Cinema.Application.Exceptions;
using Cinema.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Api.Controllers;

[ApiController]
[Route("screenings")]
public class ScreeningController : ControllerBase
{
    private readonly IScreeningService _screeningService;

    public ScreeningController(IScreeningService screeningService)
    {
        _screeningService = screeningService;
    }


    [HttpPost(Name = "ScheduleScreening")]
    public async Task<ActionResult<ScheduleScreeningResponse>> ScheduleScreening(ScheduleScreeningRequest request)
    {
        try
        {
            var response = await _screeningService.ScheduleScreeningAsync(request);
            return CreatedAtAction(nameof(GetScreeningById), new { screeningId = response.ScreeningId }, response);
        }
        catch (AuditoriumNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (FilmNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ScreeningOverlapException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while scheduling the screening.", details = ex.Message });
        }
    }


    [HttpGet(Name = "GetScreenings")]
    public async Task<ActionResult<IEnumerable<GetScreeningResponse>>> GetScreenings([FromQuery] int auditoriumId, [FromQuery] DateTime dateTime)
    {
        // Implementation for retrieving screenings based on auditoriumId and dateTime
        try
        {
            var response = await _screeningService.GetScreeningsAsync(auditoriumId, dateTime);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (AuditoriumNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving screenings.", details = ex.Message });
        }
    }


    [HttpGet("{screeningId}", Name = "GetScreeningById")]
    public async Task<ActionResult<GetScreeningResponse>> GetScreeningById(int screeningId)
    {
        try
        {
            var response = await _screeningService.GetScreeningAsync(screeningId);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ScreeningNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the screening.", details = ex.Message });
        }
    }


    [HttpDelete("{screeningId}", Name = "CancelScreening")]
    public async Task<IActionResult> CancelScreening(int screeningId)
    {
        try
        {
            await _screeningService.CancelScreeningAsync(screeningId);
            return Ok(new { message = "Screening canceled successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ScreeningNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while canceling the screening.", details = ex.Message });
        }
    }


    [HttpPatch("{screeningId}", Name = "UpdateScreening")]
    public async Task<ActionResult<UpdateScreeningResponse>> UpdateScreening(int screeningId, [FromBody] UpdateScreeningRequest request)
    {
        try
        {
            var response = await _screeningService.UpdateScreeningAsync(screeningId, request);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ScreeningNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the screening.", details = ex.Message });
        }
    }



    [HttpPost("{screeningId}/tickets", Name = "SellTicket")]
    public async Task<ActionResult> SellTickets(int screeningId, [FromQuery] int quantity)
    {
        try
        {
            await _screeningService.SellTickets(screeningId, quantity);
            return Ok(new { message = $"{quantity} tickets sold for screening ID {screeningId}." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ScreeningNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while selling tickets.", details = ex.Message });
        }
    }
}