using Ardalis.ApiEndpoints;
using DissertationMeetings.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints;

public sealed class DataEndpoint : EndpointBaseSync
    .WithoutRequest
    .WithActionResult<string>
{
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("/data")]
    public override ActionResult<string> Handle()
    {
        return Ok("data");
    }
}
