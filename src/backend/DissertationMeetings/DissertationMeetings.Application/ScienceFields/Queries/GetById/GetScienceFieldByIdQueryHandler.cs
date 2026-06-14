using DissertationMeetings.Domain.Entities.ScienceFields;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Queries.GetById;

internal sealed class GetScienceFieldByIdQueryHandler(
    IScienceFieldRepository scienceFieldRepository) : IQueryHandler<GetScienceFieldByIdQuery, Result<ScienceField>>
{
    public async ValueTask<Result<ScienceField>> Handle(GetScienceFieldByIdQuery query, CancellationToken cancellationToken)
    {
        ScienceField? scienceField = await scienceFieldRepository.GetByIdAsync(query.Id);

        if (scienceField is null)
        {
            return ScienceFieldErrors.NotFound(query.Id);
        }

        return scienceField;
    }
}
