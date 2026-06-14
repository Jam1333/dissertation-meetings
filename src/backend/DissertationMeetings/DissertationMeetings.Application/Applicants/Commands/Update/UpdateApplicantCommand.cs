using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Commands.Update;

public record UpdateApplicantCommand(
    Guid Id, 
    string Degree) : ICommand<Result<Unit>>;
