using Contract.Models;
using Loan.Storage.Storages.Loans;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Loan.Storage.Tests;

[Collection("Database")]
public class CreateLoanStorageShould : IClassFixture<StorageTestFixture>
{
    private readonly StorageTestFixture _fixture;
    private readonly Mock<ILogger<CreateLoanStorage>> _loggerMock;
    private readonly Mock<IGuidFactory> _guidFactoryMock;

    public CreateLoanStorageShould(StorageTestFixture fixture)
    {
        _fixture = fixture;
        _loggerMock = new Mock<ILogger<CreateLoanStorage>>();
        _guidFactoryMock = new Mock<IGuidFactory>();
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task CreateLoan_Successfully_WhenValidDataProvided()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var expectedGuid = Guid.NewGuid();
        _guidFactoryMock.Setup(x => x.GetGuid()).Returns(expectedGuid);

        var storage = new CreateLoanStorage(dbContext, _guidFactoryMock.Object, _loggerMock.Object);
        
        var amount = 10000m;
        var termValue = 12;
        var interestValue = 5.5m;

        // Act
        var result = await storage.CreateLoanAsync(amount, termValue, interestValue, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedGuid.ToString(), result.Number);
        Assert.Equal(amount, result.Amount);
        Assert.Equal(termValue, result.TermValue);
        Assert.Equal(interestValue, result.InterestValue);
        Assert.Equal(LoanStatus.Published, result.Status);
        Assert.True(result.CreatedAt <= DateTimeOffset.UtcNow);
        Assert.True(result.ModifiedAt <= DateTimeOffset.UtcNow);

        // Verify database
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == expectedGuid.ToString());
        Assert.NotNull(loanInDb);
        Assert.Equal(amount, loanInDb.Amount);
        Assert.Equal(termValue, loanInDb.TermValue);
        Assert.Equal(interestValue, loanInDb.InterestValue);
        Assert.Equal(LoanStatus.Published, loanInDb.Status);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task CreateLoan_WithPublishedStatus_ByDefault()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var expectedGuid = Guid.NewGuid();
        _guidFactoryMock.Setup(x => x.GetGuid()).Returns(expectedGuid);

        var storage = new CreateLoanStorage(dbContext, _guidFactoryMock.Object, _loggerMock.Object);

        // Act
        var result = await storage.CreateLoanAsync(50000m, 24, 10.0m, CancellationToken.None);

        // Assert
        Assert.Equal(LoanStatus.Published, result.Status);
        
        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == expectedGuid.ToString());
        Assert.NotNull(loanInDb);
        Assert.Equal(LoanStatus.Published, loanInDb.Status);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task CreateLoan_WithUniqueNumber_ForEachLoan()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var guid1 = Guid.NewGuid();
        var guid2 = Guid.NewGuid();
        
        _guidFactoryMock.SetupSequence(x => x.GetGuid())
            .Returns(guid1)
            .Returns(guid2);

        var storage = new CreateLoanStorage(dbContext, _guidFactoryMock.Object, _loggerMock.Object);

        // Act
        var loan1 = await storage.CreateLoanAsync(10000m, 12, 5.5m, CancellationToken.None);
        var loan2 = await storage.CreateLoanAsync(20000m, 24, 7.5m, CancellationToken.None);

        // Assert
        Assert.NotEqual(loan1.Number, loan2.Number);
        Assert.Equal(guid1.ToString(), loan1.Number);
        Assert.Equal(guid2.ToString(), loan2.Number);

        var loansInDb = await dbContext.Loans
            .Where(l => l.Number == guid1.ToString() || l.Number == guid2.ToString())
            .ToListAsync();
        
        Assert.Equal(2, loansInDb.Count);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    public async Task CreateLoan_SavesCorrectTimestamps()
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var expectedGuid = Guid.NewGuid();
        _guidFactoryMock.Setup(x => x.GetGuid()).Returns(expectedGuid);

        var storage = new CreateLoanStorage(dbContext, _guidFactoryMock.Object, _loggerMock.Object);
        var beforeCreate = DateTimeOffset.UtcNow;

        // Act
        var result = await storage.CreateLoanAsync(15000m, 18, 8.0m, CancellationToken.None);
        var afterCreate = DateTimeOffset.UtcNow;

        // Assert
        Assert.True(result.CreatedAt >= beforeCreate && result.CreatedAt <= afterCreate);
        Assert.True(result.ModifiedAt >= beforeCreate && result.ModifiedAt <= afterCreate);

        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == expectedGuid.ToString());
        Assert.NotNull(loanInDb);
        Assert.True(loanInDb.CreatedAt >= beforeCreate && loanInDb.CreatedAt <= afterCreate);
        Assert.True(loanInDb.ModifiedAt >= beforeCreate && loanInDb.ModifiedAt <= afterCreate);
    }

    [Theory]
    [Trait("Category", "Integration")]
    [Trait("Type", "Storage")]
    [InlineData(1000, 6, 3.5)]
    [InlineData(50000, 36, 12.0)]
    [InlineData(100000, 48, 15.5)]
    public async Task CreateLoan_WithDifferentValidValues(decimal amount, int termValue, decimal interestValue)
    {
        // Arrange
        var dbContext = _fixture.GetDbContext;
        var expectedGuid = Guid.NewGuid();
        _guidFactoryMock.Setup(x => x.GetGuid()).Returns(expectedGuid);

        var storage = new CreateLoanStorage(dbContext, _guidFactoryMock.Object, _loggerMock.Object);

        // Act
        var result = await storage.CreateLoanAsync(amount, termValue, interestValue, CancellationToken.None);

        // Assert
        Assert.Equal(amount, result.Amount);
        Assert.Equal(termValue, result.TermValue);
        Assert.Equal(interestValue, result.InterestValue);

        var loanInDb = await dbContext.Loans.FirstOrDefaultAsync(l => l.Number == expectedGuid.ToString());
        Assert.NotNull(loanInDb);
        Assert.Equal(amount, loanInDb.Amount);
        Assert.Equal(termValue, loanInDb.TermValue);
        Assert.Equal(interestValue, loanInDb.InterestValue);
    }
}
