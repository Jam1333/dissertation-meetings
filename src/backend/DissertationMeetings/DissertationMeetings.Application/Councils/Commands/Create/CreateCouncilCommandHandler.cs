using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.Create;

internal sealed class CreateCouncilCommandHandler(
    ICouncilRepository councilRespository) : ICommandHandler<CreateCouncilCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateCouncilCommand command, CancellationToken cancellationToken)
    {
        bool exists = await councilRespository.ExistsByCipherAsync(command.Cipher);

        if (exists)
        {
            return CouncilErrors.CipherExists(command.Cipher);
        }

        var council = Council.Create(
            command.Cipher, 
            command.Name, 
            command.Address);

        await councilRespository.CreateAsync(council);

        return council.Id;
    }
}
