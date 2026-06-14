using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Create;

public record CreateApplicantDocumentCommand(
    string DocumentName, 
    FileRequest File,
    Guid ApplicantId) : ICommand<Result<Guid>>;
