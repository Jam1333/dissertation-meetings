using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Applicants.Mappings;
using DissertationMeetings.Application.Applicants.Models;
using DissertationMeetings.Domain.Entities.Applicants;
using DissertationMeetings.Domain.Entities.Aspirants;
using Mediator;

namespace DissertationMeetings.Application.Applicants.Queries.GetAll;

internal sealed class GetAllApplicantsQueryHandler(
    IApplicantRepository applicantRepository) : IQueryHandler<GetAllApplicantsQuery, PagedList<ApplicantResponse>>
{
    public async ValueTask<PagedList<ApplicantResponse>> Handle(GetAllApplicantsQuery query, CancellationToken cancellationToken)
    {
        List<Applicant> applicants = await applicantRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SearchTerm,
            query.ResearcherId,
            query.IncludeApplicantDocuments,
            query.IgnoreIrrelevant);

        int totalCount = await applicantRepository.GetCountAsync(
            query.SearchTerm,
            query.ResearcherId,
            query.IgnoreIrrelevant);

        var applicantsList = PagedList<ApplicantResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            applicants.Select(a => a.MapToResponse()));

        return applicantsList;
    }
}
