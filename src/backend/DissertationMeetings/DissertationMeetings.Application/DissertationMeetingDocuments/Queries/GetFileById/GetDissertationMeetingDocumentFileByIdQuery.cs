using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetFileById;

public record GetDissertationMeetingDocumentFileByIdQuery(Guid Id) : IQuery<Result<FileResponse>>;
