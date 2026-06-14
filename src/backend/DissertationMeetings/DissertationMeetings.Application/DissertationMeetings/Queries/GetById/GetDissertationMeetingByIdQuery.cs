using DissertationMeetings.Application.DissertationMeetings.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Queries.GetById;

public record GetDissertationMeetingByIdQuery(
    Guid Id, 
    bool IncludeMembers, 
    bool IncludeDocuments) : IQuery<Result<DissertationMeetingResponse>>;
