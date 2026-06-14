using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Commands.Delete;

public record DeleteApplicantDocumentCommand(Guid Id) : ICommand<Result<Unit>>;
