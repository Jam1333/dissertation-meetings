using DissertationMeetings.Application.MeetingMembers.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Queries.GetById;

public record GetMeetingMemberByIdQuery(Guid Id) : IQuery<Result<MeetingMemberResponse>>;
