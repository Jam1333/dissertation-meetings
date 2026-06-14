using DissertationMeetings.Domain.Constants;
using DissertationMeetings.Domain.ResultPattern;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Extensions;

public static class ResultExtensions
{
    public static ObjectResult ToProblemDetails<T>(this Result<T> result)
    {
        if (!result.IsFailure)
        {
            throw new ApplicationException("There's no error in result");
        }

        Error error = result.Error;

        int statusCode = GetStatusCode(error);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = GetTitle(statusCode),
            Type = GetType(statusCode),
            Detail = error.Message,
        };

        problemDetails.Extensions = error.Metadata!;

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };

        static int GetStatusCode(Error error) => (error.Metadata.GetValueOrDefault(ErrorConstants.StatusCode) as int?) ?? 500;

        static string GetTitle(int statusCode) =>
          statusCode switch
          {
              400 => "Bad Request",
              401 => "Unauthorized",
              404 => "Not Found",
              409 => "Conflict",
              _ => "Server Failure",
          };

        static string GetType(int statusCode) =>
          statusCode switch
          {
              400 => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
              401 => "https://tools.ietf.org/html/rfc7235#section-3.1",
              404 => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
              409 => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
              _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
          };
    }
}
