using Loan.Domain.DependencyInjection;
using Loan.Storage;
using Loan.Storage.DependencyInjection;
using Loan.WebApi.Middleware;
using Microsoft.EntityFrameworkCore;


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
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ResultFilter>();
        });
        
        // Добавляем CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                var origins = builder.Configuration.GetSection("CORS:AllowedOrigins").Get<string[]>();
                policy.WithOrigins(origins ?? Array.Empty<string>())
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        
        var zsConnection=builder.Configuration.GetConnectionString("Postgres");
        builder.Services.AddDomain().AddDomainStorage(zsConnection);
        builder.Services.AddTransient<DbLoanContext>();
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            
            // 🔧 Автоматическая миграция
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DbLoanContext>();
                db.Database.Migrate(); // применяет все доступные миграции
            }
        }
        // Используем CORS
        app.UseCors("AllowFrontend");

        //app.UseHttpsRedirection();
        app.MapControllers();
        app.UseAuthorization();
        
        app.UseMiddleware<ErrorHandlerMiddleware>();
        app.Run();
    }
}