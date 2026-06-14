using DissertationMeetings.Application.CouncilSpecialities.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilSpecialities.Queries.GetById;

public record GetCouncilSpecialityByIdQuery(Guid Id) : IQuery<Result<CouncilSpecialityResponse>>;
