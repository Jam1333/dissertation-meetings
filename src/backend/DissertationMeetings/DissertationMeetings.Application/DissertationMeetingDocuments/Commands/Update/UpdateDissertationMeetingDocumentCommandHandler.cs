using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Update;

internal sealed class UpdateDissertationMeetingDocumentCommandHandler(
    IDissertationMeetingDocumentRepository dissertationMeetingDocumentRepository) : ICommandHandler<UpdateDissertationMeetingDocumentCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateDissertationMeetingDocumentCommand command, CancellationToken cancellationToken)
    {
        DissertationMeetingDocument? dissertationMeetingDocument = await dissertationMeetingDocumentRepository.GetByIdAsync(command.Id);

        if (dissertationMeetingDocument is null)
        {
            return DissertationMeetingDocumentErrors.NotFound(command.Id);
        }

        dissertationMeetingDocument.UpdateDocumentName(command.DocumentName);

        await dissertationMeetingDocumentRepository.UpdateAsync(dissertationMeetingDocument);

        return Unit.Value;
    }
}
