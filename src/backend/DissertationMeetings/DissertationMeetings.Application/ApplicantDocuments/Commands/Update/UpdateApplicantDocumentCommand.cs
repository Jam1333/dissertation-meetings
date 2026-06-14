using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Update;

public record UpdateApplicantDocumentCommand(
    Guid Id, 
    string DocumentName) : ICommand<Result<Unit>>;
