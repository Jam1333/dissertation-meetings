using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.Researchers;

public sealed class Researcher : Entity
{
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public string Patronymic { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Address { get; private set; }
    public IEnumerable<ResearcherVoiceSample> ResearcherVoiceSamples { get; set; } = [];
    public IEnumerable<Applicant> Applicants { get; set; } = [];

    private Researcher() { }

    private Researcher(
        string name,
        string surname,
        string patronymic,
        string? phoneNumber,
        string? address)
    {
        Name = name;
        Surname = surname;
        Patronymic = patronymic;
        PhoneNumber = phoneNumber;
        Address = address;
    }

    public static Researcher Create(
        string name,
        string surname,
        string patronymic,
        string? phoneNumber,
        string? address)
    {
        return new Researcher(
            name,
            surname,
            patronymic,
            phoneNumber,
            address);
    }

    public string GetFullName()
    {
        return $"{Surname} {Name} {Patronymic}";
    }

    public void UpdatePersonalInformation(string name, string surname, string patronymic)
    {
        Name = name;
        Surname = surname;
        Patronymic = patronymic;
    }

    public void UpdateContactInformation(string? phoneNumber, string? address)
    {
        PhoneNumber = phoneNumber;
        Address = address;
    }
}
