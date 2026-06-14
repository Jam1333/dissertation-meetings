using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;

public sealed class ScientificSpecialitiesGroup : Entity
{
    public string Cipher { get; private set; }
    public string Name { get; private set; }
    public Guid ScienceFieldId { get; private set; }
    public ScienceField ScienceField { get; set; } = null!;
    public IEnumerable<ScientificSpeciality> ScientificSpecialities { get; set; } = [];

    private ScientificSpecialitiesGroup() { }

    public ScientificSpecialitiesGroup(
        string cipher,
        string name,
        Guid scienceFieldId)
    {
        Cipher = cipher;
        Name = name;
        ScienceFieldId = scienceFieldId;
    }

    public static ScientificSpecialitiesGroup Create(
        string cipher, 
        string name, 
        Guid scienceFieldId)
    {
        return new ScientificSpecialitiesGroup(
            cipher, 
            name, 
            scienceFieldId);
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
