using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Loan.Storage.Tests;
public class StorageTestFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer= new PostgreSqlBuilder("postgres:17").Build();
    public DbLoanContext GetDbContext =>
        new(new DbContextOptionsBuilder<DbLoanContext>()
            .UseNpgsql(_dbContainer.GetConnectionString()).Options);
    
    public virtual async  Task InitializeAsync()
    {
        await _dbContainer.StartAsync();
        var categoryDbContext = GetDbContext;
        await categoryDbContext.Database.MigrateAsync();
    }
    
    public async Task DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
    }
}