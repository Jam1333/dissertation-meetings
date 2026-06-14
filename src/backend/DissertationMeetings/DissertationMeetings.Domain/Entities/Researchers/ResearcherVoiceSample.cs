using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.Researchers;

public sealed class ResearcherVoiceSample : Entity
{
    public string FileName { get; private set; }
    public byte[] FileContent { get; private set; }
    public Guid ResearcherId { get; private set; }
    public Researcher Researcher { get; set; } = null!;

    private ResearcherVoiceSample() { }

    private ResearcherVoiceSample(
        string fileName,
        byte[] fileContent,
        Guid researcherId)
    {
        FileName = fileName;
        FileContent = fileContent;
        ResearcherId = researcherId;
    }

    public static ResearcherVoiceSample Create(
        string fileName, 
        byte[] fileContent,
        Guid researcherId)
    {
        return new ResearcherVoiceSample(
            fileName,
            fileContent,
            researcherId);
    }

    public void Update(string fileName, byte[] fileContent)
    {
        FileName = fileName;
        FileContent = fileContent;
    }
}
