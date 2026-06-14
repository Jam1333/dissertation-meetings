using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.ToggleIrrelevant;

public record ToggleApplicantDocumentIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
