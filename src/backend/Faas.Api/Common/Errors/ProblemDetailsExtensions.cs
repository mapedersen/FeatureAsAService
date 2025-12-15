using Microsoft.AspNetCore.Mvc;

namespace Faas.Api.Common.Errors;

/// <summary>
/// Extension methods for creating standardized ProblemDetails responses.
/// </summary>
public static class ProblemDetailsExtensions
{
    /// <summary>
    /// Creates a validation error problem details response.
    /// </summary>
    public static ProblemDetails ValidationError(string detail, IDictionary<string, string[]>? errors = null)
    {
        var problem = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "Validation Error",
            Status = StatusCodes.Status400BadRequest,
            Detail = detail
        };

        if (errors != null)
        {
            problem.Extensions["errors"] = errors;
        }

        return problem;
    }

    /// <summary>
    /// Creates a not found problem details response.
    /// </summary>
    public static ProblemDetails NotFound(string resourceType, string identifier)
    {
        return new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            Title = "Resource Not Found",
            Status = StatusCodes.Status404NotFound,
            Detail = $"{resourceType} with identifier '{identifier}' was not found."
        };
    }

    /// <summary>
    /// Creates an unauthorized problem details response.
    /// </summary>
    public static ProblemDetails Unauthorized(string detail = "Authentication is required to access this resource.")
    {
        return new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
            Title = "Unauthorized",
            Status = StatusCodes.Status401Unauthorized,
            Detail = detail
        };
    }

    /// <summary>
    /// Creates a forbidden problem details response.
    /// </summary>
    public static ProblemDetails Forbidden(string detail = "You do not have permission to access this resource.")
    {
        return new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.3",
            Title = "Forbidden",
            Status = StatusCodes.Status403Forbidden,
            Detail = detail
        };
    }

    /// <summary>
    /// Creates a conflict problem details response.
    /// </summary>
    public static ProblemDetails Conflict(string detail)
    {
        return new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.8",
            Title = "Conflict",
            Status = StatusCodes.Status409Conflict,
            Detail = detail
        };
    }
}
