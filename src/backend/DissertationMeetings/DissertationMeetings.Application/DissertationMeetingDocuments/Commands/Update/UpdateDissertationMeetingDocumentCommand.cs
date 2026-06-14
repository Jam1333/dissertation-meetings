using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Update;

public record UpdateDissertationMeetingDocumentCommand(
    Guid Id, 
    string DocumentName) : ICommand<Result<Unit>>;
