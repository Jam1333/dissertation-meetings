using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.Delete;

internal sealed class DeleteExpertCommandHandler(
    IExpertRepository expertRepository) : ICommandHandler<DeleteExpertCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteExpertCommand command, CancellationToken cancellationToken)
    {
        Expert? expert = await expertRepository.GetByIdAsync(command.Id);

        if (expert is null)
        {
            return ExpertErrors.NotFound(command.Id);
        }

        await expertRepository.DeleteAsync(expert);

        return Unit.Value;
    }
}
