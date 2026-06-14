using DissertationMeetings.Domain.Entities.ScienceBranches;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.SpecialityScienceBranches;

public sealed class SpecialityScienceBranch : Entity
{
    public Guid ScienceBranchId { get; private set; }
    public ScienceBranch ScienceBranch { get; private set; } = null!;
    public Guid ScientificSpecialityId { get; private set; }
    public ScientificSpeciality ScientificSpeciality { get; set; } = null!;

    private SpecialityScienceBranch() { }

    private SpecialityScienceBranch(
        Guid scienceBranchId, 
        Guid scientificSpecialityId)
    {
        ScienceBranchId = scienceBranchId;
        ScientificSpecialityId = scientificSpecialityId;
    }

    public static SpecialityScienceBranch Create(
        Guid scienceBranchId,
        Guid scientificSpecialityId)
    {
        return new SpecialityScienceBranch(
            scienceBranchId, 
            scientificSpecialityId);
    }
}
