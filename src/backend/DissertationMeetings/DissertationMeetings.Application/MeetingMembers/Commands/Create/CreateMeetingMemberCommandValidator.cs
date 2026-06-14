using DissertationMeetings.Domain.Entities.MeetingMembers;
using FluentValidation;

namespace DissertationMeetings.Application.MeetingMembers.Commands.Create;

internal sealed class CreateMeetingMemberCommandValidator : AbstractValidator<CreateMeetingMemberCommand>
{
    public CreateMeetingMemberCommandValidator()
    {
        RuleFor(c => c.ParticipationStatus)
            .Must(ps => Enum.IsDefined(typeof(ParticipationStatus), ps))
            .WithMessage("Specified participation status doesn't exist");

        RuleFor(c => c.PresenceStatus)
            .Must(ps => Enum.IsDefined(typeof(PresenceStatus), ps))
            .WithMessage("Specified prescence status doesn't exist");
    }
}
