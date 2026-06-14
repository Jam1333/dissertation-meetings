using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.ToggleIrrelevant;

internal sealed class ToggleDissertationMeetingDocumentIrrelevantCommandHandler(
    IDissertationMeetingDocumentRepository dissertationMeetingDocumentRepository) : ICommandHandler<ToggleDissertationMeetingDocumentIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleDissertationMeetingDocumentIrrelevantCommand command, CancellationToken cancellationToken)
    {
        DissertationMeetingDocument? dissertationMeetingDocument = await dissertationMeetingDocumentRepository.GetByIdAsync(command.Id);

        if (dissertationMeetingDocument is null)
        {
            return DissertationMeetingDocumentErrors.NotFound(command.Id);
        }

        dissertationMeetingDocument.ToggleIrrelevantFlag();

        await dissertationMeetingDocumentRepository.UpdateAsync(dissertationMeetingDocument);

        return Unit.Value;
    }
}
