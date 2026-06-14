using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.ScientificSpecialities;

public sealed class ScientificSpeciality : Entity
{
    public string Cipher { get; private set; }
    public string Name { get; private set; }
    public Guid ScientificSpecialitiesGroupId { get; private set; }
    public ScientificSpecialitiesGroup ScientificSpecialitiesGroup { get; set; } = null!;
    public IEnumerable<SpecialityScienceBranch> SpecialityScienceBranches { get; set; } = [];

    private ScientificSpeciality() { }

    private ScientificSpeciality(
        string cipher, 
        string name, 
        Guid scietificSpecialitiesGroupId)
    {
        Cipher = cipher;
        Name = name;
        ScientificSpecialitiesGroupId = scietificSpecialitiesGroupId;
    }

    public static ScientificSpeciality Create(string cipher, string name, Guid scietificSpecialitiesGroupId)
    {
        return new ScientificSpeciality(
            cipher, 
            name, 
            scietificSpecialitiesGroupId);
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
