using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.Councils;

public sealed class Council : Entity
{
    public string Cipher { get; private set; }
    public string Name { get; private set; }
    public string Address { get; private set; }
    public IEnumerable<CouncilSpeciality> CouncilSpecialities { get; set; } = [];
    public IEnumerable<CouncilMember> CouncilMembers { get; set; } = [];

    private Council() { }

    private Council(
        string cipher, 
        string name, 
        string address)
    {
        Cipher = cipher;
        Name = name;
        Address = address;
    }

    public static Council Create(
        string cipher,
        string name,
        string address)
    {
        return new Council(
            cipher,
            name,
            address);
    }

    public void UpdateInformation(
        string cipher, 
        string name, 
        string address)
    {
        Cipher = cipher;
        Name = name;
        Address = address;
    }
}
