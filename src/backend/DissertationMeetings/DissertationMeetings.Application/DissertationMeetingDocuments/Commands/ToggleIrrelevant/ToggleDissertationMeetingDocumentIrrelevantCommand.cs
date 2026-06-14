using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.ToggleIrrelevant;

public record ToggleDissertationMeetingDocumentIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
