using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Create;

internal sealed class CreateDissertationMeetingDocumentCommandHandler(
    IDissertationMeetingDocumentRepository dissertationMeetingDocumentRepository,
    IDissertationMeetingRepository dissertationMeetingRepository) : ICommandHandler<CreateDissertationMeetingDocumentCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateDissertationMeetingDocumentCommand command, CancellationToken cancellationToken)
    {
        bool dissertationMeetingExists = await dissertationMeetingRepository.ExistsByIdAsync(command.DissertationMeetingId);

        if (!dissertationMeetingExists)
        {
            return DissertationMeetingErrors.NotFound(command.DissertationMeetingId);
        }

        var dissertationMeetingDocument = DissertationMeetingDocument.Create(
            command.DocumentName,
            command.File.FileName,
            await command.File.ReadAllBytesAsync(),
            command.DissertationMeetingId);

        await dissertationMeetingDocumentRepository.CreateAsync(dissertationMeetingDocument);

        return dissertationMeetingDocument.Id;
    }
}
