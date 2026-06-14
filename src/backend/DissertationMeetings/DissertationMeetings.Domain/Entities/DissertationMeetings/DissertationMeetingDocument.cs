using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.DissertationMeetings;

public sealed class DissertationMeetingDocument : Entity
{
    public string DocumentName { get; private set; }
    public string FileName { get; private set; }
    public byte[] FileContent { get; private set; }
    public Guid DissertationMeetingId { get; private set; }
    public DissertationMeeting DissertationMeeting { get; set; } = null!;

    private DissertationMeetingDocument() { }

    private DissertationMeetingDocument(
        string documentName,
        string fileName,
        byte[] fileContent,
        Guid dissertationMeetingId)
    {
        DocumentName = documentName;
        FileName = fileName;
        FileContent = fileContent;
        DissertationMeetingId = dissertationMeetingId;
    }

    public static DissertationMeetingDocument Create(
        string documentName,
        string fileName,
        byte[] fileContent,
        Guid dissertationMeetingId)
    {
        return new DissertationMeetingDocument(
            documentName,
            fileName,
            fileContent,
            dissertationMeetingId);
    }

    public void UpdateDocumentName(string documentName)
    {
        DocumentName = documentName;
    }
}
