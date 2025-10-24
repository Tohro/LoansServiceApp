using Microsoft.Extensions.DependencyInjection;

namespace Loan.Domain.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
    
        services
            .AddMediatR(opt =>opt
                .RegisterServicesFromAssemblyContaining<Models.Loan>());
    
        return services;
    }
}