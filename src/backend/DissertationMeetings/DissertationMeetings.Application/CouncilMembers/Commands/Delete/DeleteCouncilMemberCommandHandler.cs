using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Commands.Delete;

internal sealed class DeleteCouncilMemberCommandHandler(
    ICouncilMemberRepository councilMemberRepository) : ICommandHandler<DeleteCouncilMemberCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteCouncilMemberCommand command, CancellationToken cancellationToken)
    {
        CouncilMember? councilMember = await councilMemberRepository.GetByIdAsync(command.Id);

        if (councilMember is null)
        {
            return CouncilMemberErrors.NotFound(command.Id);
        }

        await councilMemberRepository.DeleteAsync(councilMember);

        return Unit.Value;
    }
}
