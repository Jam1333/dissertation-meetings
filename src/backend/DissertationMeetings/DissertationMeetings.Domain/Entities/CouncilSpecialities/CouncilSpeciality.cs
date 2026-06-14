using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.CouncilSpecialities;

public sealed class CouncilSpeciality : Entity
{
    public Guid CouncilId { get; private set; }
    public Council Council { get; set; } = null!;
    public Guid SpecialityScienceBranchId { get; private set; }
    public SpecialityScienceBranch SpecialityScienceBranch { get; set; } = null!;
    public IEnumerable<DissertationMeeting> DissertationMeetings { get; set; } = [];

    private CouncilSpeciality() { }

    private CouncilSpeciality(Guid councilId, Guid specialityScienceBranchId)
    {
        CouncilId = councilId;
        SpecialityScienceBranchId = specialityScienceBranchId;
    }

    public static CouncilSpeciality Create(
        Guid councilId, 
        Guid specialityScienceBranchId)
    {
        return new CouncilSpeciality(
            councilId,
            specialityScienceBranchId);
    }
}
