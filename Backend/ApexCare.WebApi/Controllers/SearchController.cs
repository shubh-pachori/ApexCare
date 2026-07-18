using ApexCare.Application.Search.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApexCare.WebApi.Controllers;

[Authorize]
public class SearchController : ApiControllerBase
{
    [HttpGet("history")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        var result = await Mediator.Send(new SearchHistoryQuery(q));
        return Ok(result);
    }
}
