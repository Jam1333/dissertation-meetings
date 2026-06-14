using DissertationMeetings.Application.Researchers.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Researchers.Queries.GetById;

public record GetResearcherByIdQuery(
    Guid Id, 
    bool IncludeVoiceSample) : IQuery<Result<ResearcherResponse>>;
