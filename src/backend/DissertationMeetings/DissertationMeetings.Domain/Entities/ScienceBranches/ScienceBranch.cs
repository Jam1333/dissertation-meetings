using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.ScienceBranches;

public sealed class ScienceBranch : Entity
{
    public string Name { get; private set; }
    public IEnumerable<SpecialityScienceBranch> SpecialityScienceBranches { get; set; } = [];

    private ScienceBranch() { }

    private ScienceBranch(string name)
    {
        Name = name;
    }

    public static ScienceBranch Create(string name)
    {
        return new ScienceBranch(name);
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
