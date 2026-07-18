using ApexCare.Application.Appointments.Commands;
using ApexCare.Application.Appointments.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApexCare.WebApi.Controllers;

[Authorize]
public class AppointmentsController : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Book([FromBody] BookAppointmentCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetList), new { }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList()
    {
        var result = await Mediator.Send(new GetAppointmentsQuery());
        return Ok(result);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var result = await Mediator.Send(new CancelAppointmentCommand(id));
        if (!result) return NotFound();
        return NoContent();
    }
}
