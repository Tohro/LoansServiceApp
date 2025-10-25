using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;
using Loan.Domain.UseCases.LoanOperations.FiltersQuery;
using Loan.Domain.UseCases.LoanOperations.GetLoans;
using Loan.Storage.Storages.Loans;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Loan.Storage.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDomainStorage(this IServiceCollection services, string? dbConnectionString)
    {
        services.AddDbContextPool<DbLoanContext>(x => x.UseNpgsql(dbConnectionString))
            .AddScoped<IGuidFactory, GuidFactory>();
    
        services.AddScoped<ICreateLoanStorage, CreateLoanStorage>()
            .AddScoped<IGetAllLoansStorage, GetAllLoansStorage>()
            .AddScoped<IUpdateLoanStorage, UpdateLoanStorage>()
            .AddScoped<IFilterStorage,FilterStorage>();

      
        services.AddSingleton<IUnitOfWork>(s => new UnitOfWork(s));
        return services;
    }
}