using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ApplicantDocuments.Queries.GetFileById;

public record GetApplicantDocumentFileByIdQuery(Guid Id) : IQuery<Result<FileResponse>>;
