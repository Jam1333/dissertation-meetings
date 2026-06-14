using DissertationMeetings.Domain.ResultPattern;
using Mediator;
using System.Windows.Input;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.Delete;

public record DeleteDissertationMeetingCommand(Guid Id) : ICommand<Result<Unit>>;
