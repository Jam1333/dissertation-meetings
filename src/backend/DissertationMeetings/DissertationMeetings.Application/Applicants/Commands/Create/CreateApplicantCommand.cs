using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Commands.Create;

public record CreateApplicantCommand(
    string Degree, 
    Guid ResearcherId) : ICommand<Result<Guid>>;
