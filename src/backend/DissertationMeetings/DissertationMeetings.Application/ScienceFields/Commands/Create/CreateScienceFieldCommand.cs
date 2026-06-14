using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.Create;

public record CreateScienceFieldCommand(
    string Cipher,
    string Name) : ICommand<Result<Guid>>;
