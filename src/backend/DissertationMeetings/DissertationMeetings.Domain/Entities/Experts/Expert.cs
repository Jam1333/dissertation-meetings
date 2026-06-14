using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.Experts;

public sealed class Expert : Entity
{
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public string Patronymic { get; private set; }
    public string? Degree { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Address { get; private set; }
    public IEnumerable<ExpertVoiceSample> ExpertVoiceSamples { get; private set; } = [];
    public IEnumerable<CouncilMember> CouncilMembers { get; set; } = [];

    private Expert() { }

    private Expert(
        string name, 
        string surname, 
        string patronymic, 
        string? degree,
        string? phoneNumber, 
        string? address)
    {
        Name = name;
        Surname = surname;
        Patronymic = patronymic;
        Degree = degree;
        PhoneNumber = phoneNumber;
        Address = address;
    }

    public static Expert Create(
        string name, 
        string surname, 
        string patronymic, 
        string? degree,
        string? phoneNumber, 
        string? address)
    {
        return new Expert(
            name,
            surname,
            patronymic,
            degree,
            phoneNumber,
            address);
    }

    public string GetFullName()
    {
        return $"{Surname} {Name} {Patronymic}";
    }

    public void UpdatePersonalInformation(
        string name,
        string surname,
        string patronymic,
        string? degree)
    {
        Name = name;
        Surname = surname;
        Patronymic = patronymic;
        Degree = degree;
    }

    public void UpdateContactInformation(string? phoneNumber, string? address)
    {
        PhoneNumber = phoneNumber;
        Address = address;
    }
}
