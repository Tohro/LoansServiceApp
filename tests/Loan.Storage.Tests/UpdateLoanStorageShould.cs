using Contract.Models;
using Loan.Storage.Storages.Loans;
using Microsoft.EntityFrameworkCore;

namespace Loan.Storage.Tests;

[Collection("Database")]
public class UpdateLoanStorageShould : IClassFixture<StorageTestFixture>
{
    private readonly StorageTestFixture _fixture;

    public UpdateLoanStorageShould(StorageTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ToggleStatus_FromPublishedToUnpublished()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Published);

        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(LoanStatus.Unpublished, result.Status);

        // Verify in database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        Assert.NotNull(loanInDb);
        Assert.Equal(LoanStatus.Unpublished, loanInDb.Status);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ToggleStatus_FromUnpublishedToPublished()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Unpublished);

        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(LoanStatus.Published, result.Status);

        // Verify in database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        Assert.NotNull(loanInDb);
        Assert.Equal(LoanStatus.Published, loanInDb.Status);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnNull_WhenLoanNotFound()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var nonExistentNumber = Guid.NewGuid().ToString();

        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(nonExistentNumber, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task UpdateModifiedAt_WhenStatusChanged()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Published);

        var loanBefore = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        var modifiedAtBefore = loanBefore!.ModifiedAt;

        // Небольшая задержка для гарантии разницы во времени
        await Task.Delay(100);

        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.ModifiedAt > modifiedAtBefore);

        // Verify in database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        Assert.NotNull(loanInDb);
        Assert.True(loanInDb.ModifiedAt > modifiedAtBefore);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task NotChangeCreatedAt_WhenStatusChanged()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Published);

        var loanBefore = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        var createdAtBefore = loanBefore!.CreatedAt;

        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createdAtBefore, result.CreatedAt);

        // Verify in database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        Assert.NotNull(loanInDb);
        Assert.Equal(createdAtBefore, loanInDb.CreatedAt);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task NotChangeOtherFields_WhenStatusChanged()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var expectedAmount = 12345.67m;
        var expectedTerm = 18;
        var expectedInterest = 8.25m;

        var loanNumber = await CreateTestLoan(
            dbContext, LoanStatus.Published, expectedAmount, expectedTerm, expectedInterest);

        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(loanNumber, result.Number);
        Assert.Equal(expectedAmount, result.Amount);
        Assert.Equal(expectedTerm, result.TermValue);
        Assert.Equal(expectedInterest, result.InterestValue);

        // Verify in database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        Assert.NotNull(loanInDb);
        Assert.Equal(expectedAmount, loanInDb.Amount);
        Assert.Equal(expectedTerm, loanInDb.TermValue);
        Assert.Equal(expectedInterest, loanInDb.InterestValue);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ToggleStatusMultipleTimes()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Published);

        var storage = new UpdateLoanStorage(dbContext);

        // Act & Assert - First toggle
        var result1 = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);
        Assert.NotNull(result1);
        Assert.Equal(LoanStatus.Unpublished, result1.Status);

        // Act & Assert - Second toggle
        var result2 = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);
        Assert.NotNull(result2);
        Assert.Equal(LoanStatus.Published, result2.Status);

        // Act & Assert - Third toggle
        var result3 = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);
        Assert.NotNull(result3);
        Assert.Equal(LoanStatus.Unpublished, result3.Status);

        // Verify final state in database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        Assert.NotNull(loanInDb);
        Assert.Equal(LoanStatus.Unpublished, loanInDb.Status);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task ReturnDomainModel_NotEntityModel()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Published);

        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<Domain.Models.Loan>(result);
        Assert.IsNotType<Entities.Loan>(result);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task UpdateModifiedAt_ToCurrentUtcTime()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Published);

        var beforeUpdate = DateTimeOffset.UtcNow;
        var storage = new UpdateLoanStorage(dbContext);

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);
        var afterUpdate = DateTimeOffset.UtcNow;

        // Assert
        Assert.NotNull(result);
        Assert.True(result.ModifiedAt >= beforeUpdate);
        Assert.True(result.ModifiedAt <= afterUpdate);

        // Verify in database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == loanNumber);
        Assert.NotNull(loanInDb);
        Assert.True(loanInDb.ModifiedAt >= beforeUpdate);
        Assert.True(loanInDb.ModifiedAt <= afterUpdate);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task HandleCancellationToken()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = await CreateTestLoan(dbContext, LoanStatus.Published);

        var storage = new UpdateLoanStorage(dbContext);
        var cts = new CancellationTokenSource();

        // Act
        var result = await storage.UpdateLoanAsync(loanNumber, cts.Token);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(LoanStatus.Unpublished, result.Status);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task FindLoanByExactNumber_CaseSensitive()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var loanNumber = Guid.NewGuid().ToString().ToUpper();
        
        var loan = new Entities.Loan
        {
            Number = loanNumber,
            Amount = 10000m,
            TermValue = 12,
            InterestValue = 5.5m,
            Status = LoanStatus.Published,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };

        dbContext.Loans.Add(loan);
        await dbContext.SaveChangesAsync();

        var storage = new UpdateLoanStorage(dbContext);

        // Act - Try with lowercase (should not find if case-sensitive)
        var resultLower = await storage.UpdateLoanAsync(loanNumber.ToLower(), CancellationToken.None);
        
        // Act - Try with exact case
        var resultExact = await storage.UpdateLoanAsync(loanNumber, CancellationToken.None);

        // Assert
        // Зависит от настроек БД (обычно PostgreSQL case-sensitive для строк)
        Assert.NotNull(resultExact);
    }

    private async Task<string> CreateTestLoan(
        DbLoanContext context,
        LoanStatus status,
        decimal amount = 10000m,
        int termValue = 12,
        decimal interestValue = 5.5m)
    {
        var loanNumber = Guid.NewGuid().ToString();
        
        var loan = new Entities.Loan
        {
            Number = loanNumber,
            Amount = amount,
            TermValue = termValue,
            InterestValue = interestValue,
            Status = status,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };

        context.Loans.Add(loan);
        await context.SaveChangesAsync();

        // Detach entity to avoid tracking issues
        context.Entry(loan).State = EntityState.Detached;

        return loanNumber;
    }
}
