using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.UpdateContact;

internal sealed class UpdateExpertContactCommandHandler(
    IExpertRepository expertRepository) : ICommandHandler<UpdateExpertContactCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateExpertContactCommand command, CancellationToken cancellationToken)
    {
        Expert? expert = await expertRepository.GetByIdAsync(command.Id);

        if (expert is null)
        {
            return ExpertErrors.NotFound(command.Id);
        }

        expert.UpdateContactInformation(
            command.PhoneNumber, 
            command.Address);

        await expertRepository.UpdateAsync(expert);

        return Unit.Value;
    }
}
