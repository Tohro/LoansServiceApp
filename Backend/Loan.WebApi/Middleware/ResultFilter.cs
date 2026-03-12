using Loan.Domain.UseCases;
using Loan.WebApi.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Loan.WebApi.Middleware;
public class ResultFilter(ProblemDetailsFactory detailsFactory, ILogger<ResultFilter> logger) : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var resultType = objectResult.Value?.GetType();
            if (resultType is not null &&
                resultType.IsGenericType &&
                resultType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var successProp = resultType.GetProperty("Success");
                var errorException = resultType.GetProperty("errorException");
                var valueProp = resultType.GetProperty("Value");

                var success = (bool?)successProp?.GetValue(objectResult.Value) ?? false;
                var error = (Exception?)errorException?.GetValue(objectResult.Value);
                var value = valueProp?.GetValue(objectResult.Value);

                if (success)
                {
                    logger.LogInformation("Successful ResultFilter execution. Type: {ValueType}, Path: {Path}",
                        value?.GetType().Name ?? "unknown", context.HttpContext.Request.Path);

                    context.Result = new ObjectResult(value)
                    {
                        DeclaredType = value?.GetType() ?? typeof(object),
                        StatusCode = StatusCodes.Status200OK,
                        ContentTypes = { "application/json" }
                    };
                }
                else
                {
                   logger.LogWarning("Failed ResultFilter execution.  Path: {Path}", context.HttpContext.Request.Path);
                    if (error != null) throw error;
                }
            }
        }

        await next();
    }
}