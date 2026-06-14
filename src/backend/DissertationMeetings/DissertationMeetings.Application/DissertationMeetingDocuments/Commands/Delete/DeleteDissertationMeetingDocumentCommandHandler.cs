using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Delete;

internal sealed class DeleteDissertationMeetingDocumentCommandHandler(
    IDissertationMeetingDocumentRepository dissertationMeetingDocumentRepository) : ICommandHandler<DeleteDissertationMeetingDocumentCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteDissertationMeetingDocumentCommand command, CancellationToken cancellationToken)
    {
        DissertationMeetingDocument? dissertationMeetingDocument = await dissertationMeetingDocumentRepository.GetByIdAsync(command.Id);

        if (dissertationMeetingDocument is null)
        {
            return DissertationMeetingDocumentErrors.NotFound(command.Id);
        }

        await dissertationMeetingDocumentRepository.DeleteAsync(dissertationMeetingDocument);

        return Unit.Value;
    }
}
