using Loan.Domain.DependencyInjection;
using Loan.Storage;
using Loan.Storage.DependencyInjection;
using Loan.WebApi.Middleware;


namespace Loan.WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddControllers();
        
        var zsConnection=builder.Configuration.GetConnectionString("Postgres");
        builder.Services.AddDomain().AddDomainStorage(zsConnection);
        builder.Services.AddTransient<DbLoanContext>();
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        //app.UseHttpsRedirection();
        app.MapControllers();
        app.UseAuthorization();
        
        app.UseMiddleware<ErrorHandlerMiddleware>();
        app.Run();
    }
}