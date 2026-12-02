using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Rezi.Domain;

namespace Rezi.Api;

// Central error handling: a DomainValidationException from anywhere becomes a 400 ProblemDetails.
// Any other exception is not handled here, so ASP.NET Core answers 500 without internal details.
public class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        if (exception is not DomainValidationException) return false;

        http.Response.StatusCode = StatusCodes.Status400BadRequest;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid input",
                Detail = exception.Message,
            },
        });
    }
}
