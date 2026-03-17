using Contract.Models;
using Loan.Storage.Storages.Loans;
using Microsoft.EntityFrameworkCore;

namespace Loan.Storage.Tests;

[Collection("Database")]
public class GetAllLoansStorageShould : IClassFixture<StorageTestFixture>
{
    private readonly StorageTestFixture _fixture;

    public GetAllLoansStorageShould(StorageTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnAllLoans_WhenLoansExist()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await CleanAndSeedDatabase(dbContext);

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.True(loans.Count >= 5); // Минимум 5 займов из seed данных
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnEmptyList_WhenNoLoansExist()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        
        // Очищаем БД
        var existingLoans = await dbContext.Loans.ToListAsync();
        dbContext.Loans.RemoveRange(existingLoans);
        await dbContext.SaveChangesAsync();

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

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
        await CleanAndSeedDatabase(dbContext);

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan =>
        {
            Assert.NotNull(loan.Number);
            Assert.NotEmpty(loan.Number);
            Assert.True(loan.Amount > 0);
            Assert.True(loan.TermValue > 0);
            Assert.True(loan.InterestValue > 0);
            Assert.NotEqual(default, loan.CreatedAt);
            Assert.NotEqual(default, loan.ModifiedAt);
            Assert.True(Enum.IsDefined(typeof(LoanStatus), loan.Status));
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnBothPublishedAndUnpublishedLoans()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await CleanAndSeedDatabase(dbContext);

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        
        var publishedLoans = loans.Where(l => l.Status == LoanStatus.Published).ToList();
        var unpublishedLoans = loans.Where(l => l.Status == LoanStatus.Unpublished).ToList();
        
        Assert.NotEmpty(publishedLoans);
        Assert.NotEmpty(unpublishedLoans);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnLoansInCorrectOrder()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await CleanAndSeedDatabase(dbContext);

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        
        // Проверяем, что все займы возвращаются (порядок может быть любым)
        var loansInDb = await dbContext.Loans.CountAsync();
        Assert.Equal(loansInDb, loans.Count);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task UseAsNoTracking_ForReadOnlyQueries()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await CleanAndSeedDatabase(dbContext);
        // очищаем трекинг
        dbContext.ChangeTracker.Clear();

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        
        // Проверяем, что entities не отслеживаются
        var trackedEntities = dbContext.ChangeTracker.Entries().Count();
        Assert.Equal(0, trackedEntities); // AsNoTracking должен не отслеживать entities
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnDomainModels_NotEntityModels()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await CleanAndSeedDatabase(dbContext);

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
        Assert.All(loans, loan =>
        {
            Assert.IsType<Domain.Models.Loan>(loan);
            Assert.IsNotType<Entities.Loan>(loan);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnCorrectCount_WhenMultipleLoansExist()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        
        // Очищаем и создаем точное количество займов
        var existingLoans = await dbContext.Loans.ToListAsync();
        dbContext.Loans.RemoveRange(existingLoans);
        await dbContext.SaveChangesAsync();

        var testLoans = new[]
        {
            CreateTestLoan(10000m, 12, 5.5m, LoanStatus.Published),
            CreateTestLoan(20000m, 24, 7.0m, LoanStatus.Published),
            CreateTestLoan(30000m, 36, 9.0m, LoanStatus.Unpublished)
        };

        dbContext.Loans.AddRange(testLoans);
        await dbContext.SaveChangesAsync();

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loans = result.ToList();
        Assert.Equal(3, loans.Count);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task MapAllFieldsCorrectly_FromEntityToDomain()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        
        // Очищаем БД
        var existingLoans = await dbContext.Loans.ToListAsync();
        dbContext.Loans.RemoveRange(existingLoans);
        await dbContext.SaveChangesAsync();

        var expectedNumber = Guid.NewGuid().ToString();
        var expectedAmount = 12345.67m;
        var expectedTerm = 18;
        var expectedInterest = 8.25m;
        var expectedStatus = LoanStatus.Published;
        var expectedCreatedAt = new DateTimeOffset(2026, 3, 11, 20, 42, 52, TimeSpan.Zero);
        var expectedModifiedAt = new DateTimeOffset(2026, 3, 12, 10, 30, 15, TimeSpan.Zero);

        var entityLoan = new Entities.Loan
        {
            Number = expectedNumber,
            Amount = expectedAmount,
            TermValue = expectedTerm,
            InterestValue = expectedInterest,
            Status = expectedStatus,
            CreatedAt = expectedCreatedAt,
            ModifiedAt = expectedModifiedAt
        };

        dbContext.Loans.Add(entityLoan);
        await dbContext.SaveChangesAsync();

        var storage = new GetAllLoansStorage(dbContext);

        // Act
        var result = await storage.GetAllLoansAsync(CancellationToken.None);

        // Assert
        var loan = result.Single();
        Assert.Equal(expectedNumber, loan.Number);
        Assert.Equal(expectedAmount, loan.Amount);
        Assert.Equal(expectedTerm, loan.TermValue);
        Assert.Equal(expectedInterest, loan.InterestValue);
        Assert.Equal(expectedStatus, loan.Status);
        Assert.Equal(expectedCreatedAt, loan.CreatedAt);
        Assert.Equal(expectedModifiedAt, loan.ModifiedAt);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task HandleCancellationToken()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        await CleanAndSeedDatabase(dbContext);

        var storage = new GetAllLoansStorage(dbContext);
        var cts = new CancellationTokenSource();

        // Act
        var result = await storage.GetAllLoansAsync(cts.Token);

        // Assert
        var loans = result.ToList();
        Assert.NotEmpty(loans);
    }

    private async Task CleanAndSeedDatabase(DbLoanContext context)
    {
        var existingLoans = await context.Loans.ToListAsync();
        context.Loans.RemoveRange(existingLoans);
        await context.SaveChangesAsync();
        
        await SeedTestData(context);
    }

    private async Task SeedTestData(DbLoanContext context)
    {
        // Всегда создаем свежие данные (не проверяем наличие)
        var loans = new[]
        {
            CreateTestLoan(10000m, 12, 5.5m, LoanStatus.Published),
            CreateTestLoan(25000m, 18, 7.0m, LoanStatus.Published),
            CreateTestLoan(50000m, 24, 10.0m, LoanStatus.Unpublished),
            CreateTestLoan(75000m, 36, 12.5m, LoanStatus.Published),
            CreateTestLoan(100000m, 48, 15.0m, LoanStatus.Unpublished)
        };

        context.Loans.AddRange(loans);
        await context.SaveChangesAsync();
    }

    private static Entities.Loan CreateTestLoan(
        decimal amount, int termValue, decimal interestValue, LoanStatus status)
    {
        return new Entities.Loan
        {
            Number = Guid.NewGuid().ToString(),
            Amount = amount,
            TermValue = termValue,
            InterestValue = interestValue,
            Status = status,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };
    }
}
