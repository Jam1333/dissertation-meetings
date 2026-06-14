using DissertationMeetings.Domain.Entities.Experts;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.UpdateInformation;

internal sealed class UpdateExpertInformationCommandHandler(
    IExpertRepository expertRepository) : ICommandHandler<UpdateExpertInformationCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateExpertInformationCommand command, CancellationToken cancellationToken)
    {
        Expert? expert = await expertRepository.GetByIdAsync(command.Id);

        if (expert is null)
        {
            return ExpertErrors.NotFound(command.Id);
        }

        expert.UpdatePersonalInformation(
            command.Name,
            command.Surname,
            command.Patronymic,
            command.Degree);

        await expertRepository.UpdateAsync(expert);

        return Unit.Value;
    }
}
