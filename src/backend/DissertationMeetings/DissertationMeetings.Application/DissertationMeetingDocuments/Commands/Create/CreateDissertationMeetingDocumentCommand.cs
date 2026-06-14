using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Create;

public record CreateDissertationMeetingDocumentCommand(
    string DocumentName, 
    FileRequest File, 
    Guid DissertationMeetingId) : ICommand<Result<Guid>>;
