using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.UpdateInformation;

internal sealed class UpdateCouncilInformationCommandHandler(
    ICouncilRepository councilRespository) : ICommandHandler<UpdateCouncilInformationCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(UpdateCouncilInformationCommand command, CancellationToken cancellationToken)
    {
        Council? council = await councilRespository.GetByIdAsync(command.Id);

        if (council is null)
        {
            return CouncilErrors.NotFound(command.Id);
        }

        if (council.Cipher != command.Cipher && await councilRespository.ExistsByCipherAsync(command.Cipher))
        {
            return CouncilErrors.CipherExists(command.Cipher);
        }

        council.UpdateInformation(
            command.Cipher, 
            command.Name, 
            command.Address);

        await councilRespository.UpdateAsync(council);

        return Unit.Value;
    }
}
