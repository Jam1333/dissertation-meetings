using DissertationMeetings.Application.ApplicantDocuments.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Queries.GetById;

public record GetApplicantDocumentByIdQuery(Guid Id) : IQuery<Result<ApplicantDocumentResponse>>;
