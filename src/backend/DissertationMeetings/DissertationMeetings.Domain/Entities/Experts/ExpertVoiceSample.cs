using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.Experts;

public sealed class ExpertVoiceSample : Entity
{
    public string FileName { get; private set; }
    public byte[] FileContent { get; private set; }
    public Guid ExpertId { get; private set; }
    public Expert Expert { get; set; } = null!;

    private ExpertVoiceSample() { }

    private ExpertVoiceSample(
        string fileName,
        byte[] fileContent,
        Guid expertId)
    {
        FileName = fileName;
        FileContent = fileContent;
        ExpertId = expertId;
    }

    public static ExpertVoiceSample Create(
        string fileName,
        byte[] fileContent,
        Guid expertId)
    {
        return new ExpertVoiceSample(
            fileName,
            fileContent,
            expertId);
    }

    public void Update(string fileName, byte[] fileContent)
    {
        FileName = fileName;
        FileContent = fileContent;
    }
}
