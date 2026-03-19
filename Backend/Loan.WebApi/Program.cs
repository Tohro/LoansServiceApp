using System.Reflection;
using Loan.Domain.DependencyInjection;
using Loan.Storage;
using Loan.Storage.DependencyInjection;
using Loan.WebApi.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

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
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo 
            { 
                Title = "Loans API", 
                Version = "v1",
                Description = "API для управления заявками на займы"
            });
            
            // Включаем XML-комментарии
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            c.IncludeXmlComments(xmlPath);
        });
        
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ResultFilter>();
        });
        
        // Добавляем CORS с поддержкой переменных окружения
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                // Сначала пробуем из переменных окружения (CORS__AllowedOrigins)
                var corsEnv = builder.Configuration.GetValue<string>("CORS:AllowedOrigins");
                
                string[] origins;
                if (!string.IsNullOrEmpty(corsEnv))
                {
                    // Если есть переменная окружения - используем её
                    origins = corsEnv.Split(',', StringSplitOptions.RemoveEmptyEntries);
                    Console.WriteLine($"🌐 Using CORS from environment: {corsEnv}");
                }
                else
                {
                    // Если нет - берём из appsettings.json
                    origins = builder.Configuration.GetSection("CORS:AllowedOrigins").Get<string[]>()
                              ?? new[] { "http://localhost:8080","http://192.168.100.197:8080","http://127.0.0.1:8080","http://localhost:5173" };
                    Console.WriteLine($"🌐 Using CORS from appsettings: {string.Join(", ", origins)}");
                }
                
                policy.WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials(); // Важно для axios
            });
        });

        var zsConnection = builder.Configuration.GetConnectionString("Postgres");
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
                db.Database.Migrate();
            }
        }
        
        // Используем CORS (ВАЖНО: до Authorization)
        app.UseCors("AllowFrontend");

        app.MapControllers();
        app.UseAuthorization();
        
        app.UseMiddleware<ErrorHandlerMiddleware>();
        app.Run();
    }
}