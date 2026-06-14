using DissertationMeetings.Application.Applicants.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Queries.GetById;

public record GetApplicantByIdQuery(
    Guid Id, 
    bool IncludeApplicantDocuments) : IQuery<Result<ApplicantResponse>>;
