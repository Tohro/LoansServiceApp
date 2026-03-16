using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.ChangeLoan;
using Microsoft.Extensions.Logging;
using Moq;

namespace Loan.Domain.Tests;

public class UpdateLoanUseCaseShould
{
    private readonly Mock<ILogger<UpdateLoanUseCase>> _loggerMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUnitOfWorkScope> _scopeMock;
    private readonly Mock<IUpdateLoanStorage> _storageMock;
    private readonly UpdateLoanUseCase _useCase;

    public UpdateLoanUseCaseShould()
    {
        _loggerMock = new Mock<ILogger<UpdateLoanUseCase>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _scopeMock = new Mock<IUnitOfWorkScope>();
        _storageMock = new Mock<IUpdateLoanStorage>();

        // Setup UnitOfWork to return scope
        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_scopeMock.Object);

        // Setup scope to return storage
        _scopeMock
            .Setup(x => x.GetStorage<IUpdateLoanStorage>())
            .Returns(_storageMock.Object);

        _useCase = new UpdateLoanUseCase(_loggerMock.Object, _unitOfWorkMock.Object);
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    [MemberData(nameof(GetValidLoanNumbers))]
    public async Task UpdateLoan_Successfully_WhenLoanExists(string loanNumber)
    {
        // Arrange
        var command = new UpdateLoanCommand(loanNumber);
        var expectedLoan = CreateLoan(loanNumber);

        _storageMock
            .Setup(x => x.UpdateLoanAsync(loanNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedLoan);

        // Act
        var result = await _useCase.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Value);
        Assert.Equal(loanNumber, result.Value.Number);
        Assert.Null(result.errorException);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task ReturnFailResult_WhenLoanNotFound()
    {
        // Arrange
        var loanNumber = Guid.NewGuid().ToString();
        var command = new UpdateLoanCommand(loanNumber);

        _storageMock
            .Setup(x => x.UpdateLoanAsync(loanNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Loan.Domain.Models.Loan?)null);

        // Act
        var result = await _useCase.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Success);
        Assert.Null(result.Value);
        Assert.NotNull(result.errorException);
        Assert.IsType<Loan.Domain.DomainExceptions.NotFoundLoanDomainException>(result.errorException);
        Assert.Contains(loanNumber, result.errorException.Message);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task NotCallCommit_WhenLoanNotFound()
    {
        // Arrange
        var loanNumber = Guid.NewGuid().ToString();
        var command = new UpdateLoanCommand(loanNumber);

        _storageMock
            .Setup(x => x.UpdateLoanAsync(loanNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Loan.Domain.Models.Loan?)null);

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.Commit(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallUnitOfWork_StartScope_WhenHandleIsCalled()
    {
        // Arrange
        var command = new UpdateLoanCommand(Guid.NewGuid().ToString());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _unitOfWorkMock.Verify(x => x.StartScope(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallScope_GetStorage_WhenHandleIsCalled()
    {
        // Arrange
        var command = new UpdateLoanCommand(Guid.NewGuid().ToString());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.GetStorage<IUpdateLoanStorage>(), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallStorage_UpdateLoanAsync_WithCorrectParameters()
    {
        // Arrange
        var loanNumber = Guid.NewGuid().ToString();
        var command = new UpdateLoanCommand(loanNumber);

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _storageMock.Verify(
            x => x.UpdateLoanAsync(
                command.Number,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallScope_Commit_AfterSuccessfulUpdate()
    {
        // Arrange
        var loanNumber = Guid.NewGuid().ToString();
        var command = new UpdateLoanCommand(loanNumber);
        var loan = CreateLoan(loanNumber);

        _storageMock
            .Setup(x => x.UpdateLoanAsync(loanNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(loan);

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.Commit(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallMethods_InCorrectOrder_WhenLoanExists()
    {
        // Arrange
        var loanNumber = Guid.NewGuid().ToString();
        var command = new UpdateLoanCommand(loanNumber);
        var loan = CreateLoan(loanNumber);
        var callOrder = new List<string>();

        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("StartScope"))
            .ReturnsAsync(_scopeMock.Object);

        _scopeMock
            .Setup(x => x.GetStorage<IUpdateLoanStorage>())
            .Callback(() => callOrder.Add("GetStorage"))
            .Returns(_storageMock.Object);

        _storageMock
            .Setup(x => x.UpdateLoanAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("UpdateLoanAsync"))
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
        Assert.Equal("UpdateLoanAsync", callOrder[2]);
        Assert.Equal("Commit", callOrder[3]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task DisposeScope_AfterHandleCompletes()
    {
        // Arrange
        var command = new UpdateLoanCommand(Guid.NewGuid().ToString());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.DisposeAsync(), Times.Once);
    }

    public static IEnumerable<object[]> GetValidLoanNumbers()
    {
        yield return new object[] { Guid.NewGuid().ToString() };
        yield return new object[] { "a1b2c3d4-e5f6-7890-abcd-ef1234567890" };
        yield return new object[] { Guid.NewGuid().ToString().ToUpper() };
    }

    private static Loan.Domain.Models.Loan CreateLoan(string number)
    {
        return new Loan.Domain.Models.Loan
        {
            Number = number,
            Amount = 10000m,
            TermValue = 12,
            InterestValue = 5.5m,
            Status = Contract.Models.LoanStatus.Published,
            CreatedAt = DateTimeOffset.UtcNow,
            ModifiedAt = DateTimeOffset.UtcNow
        };
    }
}
