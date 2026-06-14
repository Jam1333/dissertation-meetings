using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.Primitives;

namespace DissertationMeetings.Domain.Entities.Applicants;

public sealed class ApplicantDocument : Entity
{
    public string DocumentName { get; private set; }
    public string FileName { get; private set; }
    public byte[] FileContent { get; private set; }
    public Guid ApplicantId { get; private set; }
    public Applicant Applicant { get; set; } = null!;

    private ApplicantDocument() { }

    private ApplicantDocument(
        string documentName, 
        string fileName, 
        byte[] fileContent, 
        Guid applicantId)
    {
        DocumentName = documentName;
        FileName = fileName;
        FileContent = fileContent;
        ApplicantId = applicantId;
    }

    public static ApplicantDocument Create(
        string documentName,
        string fileName,
        byte[] fileContent,
        Guid applicantId)
    {
        return new ApplicantDocument(
            documentName,
            fileName,
            fileContent,
            applicantId);
    }

    public void UpdateDocumentName(string documentName)
    {
        DocumentName = documentName;
    }
}
