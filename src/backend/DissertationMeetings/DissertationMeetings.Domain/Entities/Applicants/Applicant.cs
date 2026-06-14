using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.Researchers;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.Aspirants;

public sealed class Applicant : Entity
{
    public string Degree { get; private set; }
    public Guid ResearcherId { get; private set; }
    public Researcher Researcher { get; set; } = null!;
    public IEnumerable<ApplicantDocument> ApplicantDocuments { get; set; } = [];
    public IEnumerable<DissertationMeeting> DissertationMeetings { get; set; } = [];

    private Applicant() { }

    private Applicant(
        string degree,
        Guid researcherId)
    {
        Degree = degree;
        ResearcherId = researcherId;
    }

    public static Applicant Create(
        string degree,
        Guid researcherId)
    {
        return new Applicant(
            degree,
            researcherId);
    }

    public void UpdateDegree(string degree)
    {
        Degree = degree;
    }
}
