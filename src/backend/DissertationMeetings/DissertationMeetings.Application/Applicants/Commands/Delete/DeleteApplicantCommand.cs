using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Commands.Delete;

public record DeleteApplicantCommand(Guid Id) : ICommand<Result<Unit>>;
