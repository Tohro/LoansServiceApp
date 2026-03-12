using FluentValidation;
using Loan.WebApi.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Loan.Domain.DomainExceptions;

namespace Loan.WebApi.Middleware;

public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate next;

    public ErrorHandlerMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task InvokeAsync(HttpContext context,
        ProblemDetailsFactory detailsFactory,
        ILogger<ErrorHandlerMiddleware> logger)
    {
        try
        {
            await next.Invoke(context);
        }
        catch (Exception exception)
        {
            var (httpStatusCode, problemDetails) = exception switch
            {
                ValidationException validationException => 
                (
                    StatusCodes.Status400BadRequest,
                    detailsFactory.CreateFromValidation(context, validationException, StatusCodes.Status400BadRequest)
                ),
                
                NotFoundLoanDomainException notFoundException =>
                (
                    StatusCodes.Status404NotFound,
                    detailsFactory.CreateProblemDetails(context, StatusCodes.Status404NotFound, notFoundException.Message)
                ),
                
                _ =>
                (
                    StatusCodes.Status500InternalServerError,
                    detailsFactory.CreateProblemDetails(context, StatusCodes.Status500InternalServerError, "Unhandled error")
                )
            };

            switch (exception)
            {
                case ValidationException:
                    logger.LogWarning(exception, "Validation failed for {RequestPath}", context.Request.Path.Value);
                    break;
                
                case NotFoundLoanDomainException:
                    logger.LogWarning(exception, "Resource not found for {RequestPath}", context.Request.Path.Value);
                    break;
                
                default:
                    logger.LogError(exception, "Unhandled exception for {RequestPath}", context.Request.Path.Value);
                    break;
            }

            context.Response.StatusCode = httpStatusCode;
            await context.Response.WriteAsJsonAsync(problemDetails, problemDetails.GetType());
        }
    }
}