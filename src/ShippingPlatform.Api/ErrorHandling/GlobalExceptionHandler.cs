using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShippingPlatform.Modules.Booking.Application;
using ShippingPlatform.Modules.Booking.Domain;

namespace ShippingPlatform.Api.ErrorHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            CommercialEligibilityException commercialEligibilityException => commercialEligibilityException.Status switch
            {
                AgreementEligibilityStatus.CustomerNotFound => (StatusCodes.Status404NotFound, "Customer not found"),
                AgreementEligibilityStatus.AgreementNotFound => (StatusCodes.Status404NotFound, "Agreement not found"),
                AgreementEligibilityStatus.AgreementInactive => (StatusCodes.Status422UnprocessableEntity, "Agreement inactive"),
                _ => (StatusCodes.Status422UnprocessableEntity, "Agreement not eligible")
            },
            DomainValidationException => (StatusCodes.Status400BadRequest, "Invalid booking request"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected server error")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing request");
        }
        else
        {
            logger.LogWarning(exception, "Request failed with status code {StatusCode}", statusCode);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode >= StatusCodes.Status500InternalServerError
                ? "An unexpected error occurred."
                : exception.Message
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
