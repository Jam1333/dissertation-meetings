using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.Delete;

internal sealed class DeleteCouncilCommandHandler(
    ICouncilRepository councilRespository) : ICommandHandler<DeleteCouncilCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteCouncilCommand command, CancellationToken cancellationToken)
    {
        Council? council = await councilRespository.GetByIdAsync(command.Id);

        if (council is null)
        {
            return CouncilErrors.NotFound(command.Id);
        }

        await councilRespository.DeleteAsync(council);

        return Unit.Value;
    }
}
