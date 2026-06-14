namespace DissertationMeetings.Application.MeetingMemberRoles.Models;

public record MeetingMemberRoleResponse(
    Guid Id,
    string Name,
    DateTime CreatedOnUtc,
    bool Irrelevant);
