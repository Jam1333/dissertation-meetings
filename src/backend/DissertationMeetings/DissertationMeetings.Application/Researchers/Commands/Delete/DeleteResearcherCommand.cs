using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Commands.Delete;

public record DeleteResearcherCommand(Guid Id) : ICommand<Result<Unit>>;
