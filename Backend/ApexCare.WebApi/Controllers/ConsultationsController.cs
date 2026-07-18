using ApexCare.Application.ClinicalNotes.Commands;
using ApexCare.Application.ClinicalNotes.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApexCare.WebApi.Controllers;

[Authorize]
public class ConsultationsController : ApiControllerBase
{
    [HttpGet("{appointmentId}/notes")]
    public async Task<IActionResult> GetNotes(Guid appointmentId)
    {
        var result = await Mediator.Send(new GetClinicalNoteQuery(appointmentId));
        if (result == null) return NotFound(new { Message = "Clinical notes record not found." });
        return Ok(result);
    }

    [HttpPut("{appointmentId}/notes")]
    public async Task<IActionResult> UpdateNotes(Guid appointmentId, [FromBody] UpdateNotesModel model)
    {
        var command = new UpdateClinicalNoteCommand(
            appointmentId, 
            model.Subjective, 
            model.Objective, 
            model.Assessment, 
            model.Plan
        );
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("{appointmentId}/generate-soap")]
    public async Task<IActionResult> GenerateSoap(Guid appointmentId, [FromBody] GenerateSoapModel model)
    {
        var command = new GenerateSoapNoteCommand(appointmentId, model.AudioS3Key);
        var result = await Mediator.Send(command);
        return Ok(result);
    }
}

public class UpdateNotesModel
{
    public string Subjective { get; set; } = string.Empty;
    public string Objective { get; set; } = string.Empty;
    public string Assessment { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
}

public class GenerateSoapModel
{
    public string AudioS3Key { get; set; } = string.Empty;
}
