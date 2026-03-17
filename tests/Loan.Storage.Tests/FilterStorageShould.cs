using Contract.Models;
using Loan.Storage.Storages.Loans;
using Microsoft.EntityFrameworkCore;

namespace Loan.Storage.Tests;

[Collection("Database")]
public class FilterStorageShould : IClassFixture<StorageTestFixture>
{
    private readonly StorageTestFixture _fixture;

    public FilterStorageShould(StorageTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnAllLoans_WhenNoFiltersProvided()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);

        // Act
        var result = await storage.GetAllFilteredLoans(null, null, null, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.True(loans.Count >= 3); // Минимум 3 займа из seed данных
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByStatus_Published()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);

        // Act
        var result = await storage.GetAllFilteredLoans(
            LoanStatus.Published, null, null, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan => Assert.Equal(LoanStatus.Published, loan.Status));
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByStatus_Unpublished()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);

        // Act
        var result = await storage.GetAllFilteredLoans(
            LoanStatus.Unpublished, null, null, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan => Assert.Equal(LoanStatus.Unpublished, loan.Status));
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByMinAmount()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var minAmount = 20000m;

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, minAmount, null, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan => Assert.True(loan.Amount >= minAmount));
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByMaxAmount()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var maxAmount = 50000m;

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, null, maxAmount, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan => Assert.True(loan.Amount <= maxAmount));
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByAmountRange()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var minAmount = 15000m;
        var maxAmount = 60000m;

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, minAmount, maxAmount, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan =>
        {
            Assert.True(loan.Amount >= minAmount);
            Assert.True(loan.Amount <= maxAmount);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByMinTerm()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var minTerm = 24;

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, null, null, minTerm, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan => Assert.True(loan.TermValue >= minTerm));
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByMaxTerm()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var maxTerm = 24;

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, null, null, null, maxTerm, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan => Assert.True(loan.TermValue <= maxTerm));
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByTermRange()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var minTerm = 12;
        var maxTerm = 36;

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, null, null, minTerm, maxTerm, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan =>
        {
            Assert.True(loan.TermValue >= minTerm);
            Assert.True(loan.TermValue <= maxTerm);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByCombinedFilters_StatusAndAmount()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var status = LoanStatus.Published;
        var minAmount = 20000m;
        var maxAmount = 60000m;

        // Act
        var result = await storage.GetAllFilteredLoans(
            status, minAmount, maxAmount, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan =>
        {
            Assert.Equal(status, loan.Status);
            Assert.True(loan.Amount >= minAmount);
            Assert.True(loan.Amount <= maxAmount);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FilterByAllFilters()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var status = LoanStatus.Published;
        var minAmount = 10000m;
        var maxAmount = 100000m;
        var minTerm = 12;
        var maxTerm = 48;

        // Act
        var result = await storage.GetAllFilteredLoans(
            status, minAmount, maxAmount, minTerm, maxTerm, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan =>
        {
            Assert.Equal(status, loan.Status);
            Assert.True(loan.Amount >= minAmount && loan.Amount <= maxAmount);
            Assert.True(loan.TermValue >= minTerm && loan.TermValue <= maxTerm);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnEmptyList_WhenNoLoansMatchFilter()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);
        var minAmount = 1000000m; // Очень большая сумма, которой нет

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, minAmount, null, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.Empty(loans);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnLoansWithAllFields()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, null, null, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan =>
        {
            Assert.NotNull(loan.Number);
            Assert.True(loan.Amount > 0);
            Assert.True(loan.TermValue > 0);
            Assert.True(loan.InterestValue > 0);
            Assert.NotEqual(default, loan.CreatedAt);
            Assert.NotEqual(default, loan.ModifiedAt);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task UseAsNoTracking_ForReadOnlyQueries()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await SeedTestData(dbContext);

        var storage = new FilterStorage(dbContext);

        // Act
        var result = await storage.GetAllFilteredLoans(
            null, null, null, null, null, CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        
        // Проверяем, что entities не отслеживаются
        var trackedEntities = dbContext.ChangeTracker.Entries().Count();
        Assert.Equal(0, trackedEntities); // AsNoTracking должен не отслеживать entities
    }

    private async Task SeedTestData(DbLoanContext context)
    {
        // Проверяем, есть ли уже данные
        if (await context.Loans.AnyAsync())
        {
            return;
        }

        var loans = new[]
        {
            new Entities.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 10000m,
                TermValue = 12,
                InterestValue = 5.5m,
                Status = LoanStatus.Published,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            },
            new Entities.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 25000m,
                TermValue = 18,
                InterestValue = 7.0m,
                Status = LoanStatus.Published,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            },
            new Entities.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 50000m,
                TermValue = 24,
                InterestValue = 10.0m,
                Status = LoanStatus.Unpublished,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            },
            new Entities.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 75000m,
                TermValue = 36,
                InterestValue = 12.5m,
                Status = LoanStatus.Published,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            },
            new Entities.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 100000m,
                TermValue = 48,
                InterestValue = 15.0m,
                Status = LoanStatus.Unpublished,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            }
        };

        context.Loans.AddRange(loans);
        await context.SaveChangesAsync();
    }
}
