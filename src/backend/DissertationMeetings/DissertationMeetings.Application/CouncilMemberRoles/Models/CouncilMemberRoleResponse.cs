namespace DissertationMeetings.Application.CouncilMemberRoles.Models;

public record CouncilMemberRoleResponse(
    Guid Id, 
    string Name, 
    DateTime CreatedOnUtc, 
    bool Irrelevant);
