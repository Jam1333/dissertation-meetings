using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Application.CouncilSpecialities.Models;

namespace DissertationMeetings.Application.Councils.Models;

public record CouncilResponse(
    Guid Id, 
    string Cipher, 
    string Name, 
    string Address, 
    IEnumerable<CouncilSpecialityResponse> CouncilSpecialities,
    IEnumerable<CouncilMemberResponse> CouncilMembers,
    DateTime CreatedOnUtc,
    bool Irrelevant);
