using DissertationMeetings.Application.ResearcherVoiceSamples.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Queries.GetById;

public record GetResearcherVoiceSampleByIdQuery(Guid Id) : IQuery<Result<ResearcherVoiceSampleResponse>>;
