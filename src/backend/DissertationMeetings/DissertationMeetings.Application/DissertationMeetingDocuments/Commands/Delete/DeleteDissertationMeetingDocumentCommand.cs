using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Delete;

public record DeleteDissertationMeetingDocumentCommand(Guid Id) : ICommand<Result<Unit>>;
