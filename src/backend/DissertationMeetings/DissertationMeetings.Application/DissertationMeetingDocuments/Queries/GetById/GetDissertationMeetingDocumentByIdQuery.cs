using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetById;

public record GetDissertationMeetingDocumentByIdQuery(Guid Id) : IQuery<Result<DissertationMeetingDocumentResponse>>;
