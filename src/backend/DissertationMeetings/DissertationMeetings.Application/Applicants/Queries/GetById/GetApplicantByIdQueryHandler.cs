using DissertationMeetings.Application.Applicants.Mappings;
using DissertationMeetings.Application.Applicants.Models;
using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Queries.GetById;

internal sealed class GetApplicantByIdQueryHandler(
    IApplicantRepository applicantRepository) : IQueryHandler<GetApplicantByIdQuery, Result<ApplicantResponse>>
{
    public async ValueTask<Result<ApplicantResponse>> Handle(GetApplicantByIdQuery query, CancellationToken cancellationToken)
    {
        Applicant? applicant = await applicantRepository.GetByIdAsync(
            query.Id, 
            query.IncludeApplicantDocuments);

        if (applicant is null)
        {
            return ApplicantErrors.NotFound(query.Id);
        }

        return applicant.MapToResponse();
    }
}
