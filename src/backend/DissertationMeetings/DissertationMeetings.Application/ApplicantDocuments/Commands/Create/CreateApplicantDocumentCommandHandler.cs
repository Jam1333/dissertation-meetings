using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Create;

internal sealed class CreateApplicantDocumentCommandHandler(
    IApplicantDocumentRepository applicantDocumentRepository,
    IApplicantRepository applicantRepository) : ICommandHandler<CreateApplicantDocumentCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateApplicantDocumentCommand command, CancellationToken cancellationToken)
    {
        bool applicantExists = await applicantRepository.ExistsByIdAsync(command.ApplicantId);

        if (!applicantExists)
        {
            return ApplicantErrors.NotFound(command.ApplicantId);
        }

        var applicantDocument = ApplicantDocument.Create(
            command.DocumentName, 
            command.File.FileName, 
            await command.File.ReadAllBytesAsync(), 
            command.ApplicantId);

        await applicantDocumentRepository.CreateAsync(applicantDocument);

        return applicantDocument.Id;
    }
}
