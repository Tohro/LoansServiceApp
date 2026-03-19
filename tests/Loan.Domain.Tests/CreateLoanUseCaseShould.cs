using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.CreateLoan;
using Microsoft.Extensions.Logging;
using Moq;

namespace Loan.Domain.Tests;

public class CreateLoanUseCaseShould
{
    private readonly Mock<ILogger<CreateLoanUseCase>> _loggerMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUnitOfWorkScope> _scopeMock;
    private readonly Mock<ICreateLoanStorage> _storageMock;
    private readonly CreateLoanUseCase _useCase;

    public CreateLoanUseCaseShould()
    {
        _loggerMock = new Mock<ILogger<CreateLoanUseCase>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _scopeMock = new Mock<IUnitOfWorkScope>();
        _storageMock = new Mock<ICreateLoanStorage>();

        // Setup UnitOfWork to return scope
        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_scopeMock.Object);

        // Setup scope to return storage
        _scopeMock
            .Setup(x => x.GetStorage<ICreateLoanStorage>())
            .Returns(_storageMock.Object);

        _useCase = new CreateLoanUseCase(_loggerMock.Object, _unitOfWorkMock.Object);
    }

    [Theory]
    [Trait("Category", "Unit")]
    [MemberData(nameof(GetValidLoanData))]
    public async Task CreateLoan_Successfully_WhenValidDataProvided(
        decimal amount, int termValue, decimal interestValue)
    {
        // Arrange
        var command = new CreateLoanCommand(amount, termValue, interestValue);
        var expectedLoan = new Loan.Domain.Models.Loan
        {
            Number = Guid.NewGuid().ToString(),
            Amount = amount,
            TermValue = termValue,
            InterestValue = interestValue,
            Status = Contract.Models.LoanStatus.Published,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };

        _storageMock
            .Setup(x => x.CreateLoanAsync(amount, termValue, interestValue, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedLoan);

        // Act
        var result = await _useCase.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Value);
        Assert.Equal(expectedLoan.Number, result.Value.Number);
        Assert.Equal(amount, result.Value.Amount);
        Assert.Equal(termValue, result.Value.TermValue);
        Assert.Equal(interestValue, result.Value.InterestValue);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CallUnitOfWork_StartScope_WhenHandleIsCalled()
    {
        // Arrange
        var command = new CreateLoanCommand(10000m, 12, 5.5m);
        _storageMock
            .Setup(x => x.CreateLoanAsync(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Loan.Domain.Models.Loan());
        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _unitOfWorkMock.Verify(x => x.StartScope(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CallScope_GetStorage_WhenHandleIsCalled()
    {
        // Arrange
        var command = new CreateLoanCommand(10000m, 12, 5.5m);
        _storageMock
            .Setup(x => x.CreateLoanAsync(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Loan.Domain.Models.Loan());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.GetStorage<ICreateLoanStorage>(), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CallStorage_CreateLoanAsync_WithCorrectParameters()
    {
        // Arrange
        var command = new CreateLoanCommand(10000m, 12, 5.5m);
        _storageMock
            .Setup(x => x.CreateLoanAsync(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Loan.Domain.Models.Loan());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _storageMock.Verify(
            x => x.CreateLoanAsync(
                command.Amount,
                command.TermValue,
                command.InterestValue,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CallScope_Commit_AfterLoanCreation()
    {
        // Arrange
        var command = new CreateLoanCommand(10000m, 12, 5.5m);
        _storageMock
            .Setup(x => x.CreateLoanAsync(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Loan.Domain.Models.Loan());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.Commit(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CallMethods_InCorrectOrder()
    {
        // Arrange
        var command = new CreateLoanCommand(10000m, 12, 5.5m);
        var loan = CreateDefaultLoan();
        var callOrder = new List<string>();

        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("StartScope"))
            .ReturnsAsync(_scopeMock.Object);

        _scopeMock
            .Setup(x => x.GetStorage<ICreateLoanStorage>())
            .Callback(() => callOrder.Add("GetStorage"))
            .Returns(_storageMock.Object);

        _storageMock
            .Setup(x => x.CreateLoanAsync(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("CreateLoanAsync"))
            .ReturnsAsync(loan);

        _scopeMock
            .Setup(x => x.Commit(It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("Commit"))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(4, callOrder.Count);
        Assert.Equal("StartScope", callOrder[0]);
        Assert.Equal("GetStorage", callOrder[1]);
        Assert.Equal("CreateLoanAsync", callOrder[2]);
        Assert.Equal("Commit", callOrder[3]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task DisposeScope_AfterHandleCompletes()
    {
        // Arrange
        var command = new CreateLoanCommand(10000m, 12, 5.5m);
          _storageMock
            .Setup(x => x.CreateLoanAsync(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Loan.Domain.Models.Loan());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.DisposeAsync(), Times.Once);
    }

    public static IEnumerable<object[]> GetValidLoanData()
    {
        yield return new object[] { 10000m, 12, 5.5m };
        yield return new object[] { 50000m, 24, 10.0m };
        yield return new object[] { 100000m, 36, 15.5m };
        yield return new object[] { 5000m, 6, 3.5m };
    }

    private static Loan.Domain.Models.Loan CreateDefaultLoan()
    {
        return new Loan.Domain.Models.Loan
        {
            Number = Guid.NewGuid().ToString(),
            Amount = 10000m,
            TermValue = 12,
            InterestValue = 5.5m,
            Status = Contract.Models.LoanStatus.Published,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };
    }
}
