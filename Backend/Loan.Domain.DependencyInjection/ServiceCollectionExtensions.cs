using FluentValidation;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;
using LoanDomain;
using Microsoft.Extensions.DependencyInjection;

namespace Loan.Domain.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
    
        services.AddValidatorsFromAssemblyContaining<CreateLoanCommandValidator>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<CreateLoanCommandValidator>();
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
    
        return services;
    }
}