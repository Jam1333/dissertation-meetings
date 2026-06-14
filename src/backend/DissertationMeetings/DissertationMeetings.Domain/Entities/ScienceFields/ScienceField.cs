using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.ScienceFields;

public sealed class ScienceField : Entity
{
    public string Cipher { get; private set; }
    public string Name { get; private set; }
    public IEnumerable<ScientificSpecialitiesGroup> ScientificSpecialitiesGroups { get; set; } = [];

    private ScienceField() { }

    public ScienceField(
        string cipher, 
        string name)
    {
        Cipher = cipher;
        Name = name;
    }

    public static ScienceField Create(string cipher, string name)
    {
        return new ScienceField(
            cipher, 
            name);
    }

    public void UpdateName(string name)
    {
        Name = name;
    }
}
