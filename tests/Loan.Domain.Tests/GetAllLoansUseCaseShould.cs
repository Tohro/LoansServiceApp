using Contract.Models;
using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.GetLoans;
using Microsoft.Extensions.Logging;
using Moq;

namespace Loan.Domain.Tests;

public class GetAllLoansUseCaseShould
{
    private readonly Mock<ILogger<GetAllLoansUseCase>> _loggerMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUnitOfWorkScope> _scopeMock;
    private readonly Mock<IGetAllLoansStorage> _storageMock;
    private readonly GetAllLoansUseCase _useCase;

    public GetAllLoansUseCaseShould()
    {
        _loggerMock = new Mock<ILogger<GetAllLoansUseCase>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _scopeMock = new Mock<IUnitOfWorkScope>();
        _storageMock = new Mock<IGetAllLoansStorage>();

        // Setup UnitOfWork to return scope
        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_scopeMock.Object);

        // Setup scope to return storage
        _scopeMock
            .Setup(x => x.GetStorage<IGetAllLoansStorage>())
            .Returns(_storageMock.Object);

        _useCase = new GetAllLoansUseCase(_loggerMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task GetAllLoans_Successfully_WhenLoansExist()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        var expectedLoans = CreateLoansList();

        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedLoans);

        // Act
        var result = await _useCase.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Value);
        Assert.Equal(expectedLoans.Count(), result.Value.Count());
        Assert.Null(result.errorException);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task ReturnEmptyList_WhenNoLoansExist()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        var emptyList = new List<Loan.Domain.Models.Loan>();

        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyList);

        // Act
        var result = await _useCase.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallUnitOfWork_StartScope_WhenHandleIsCalled()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(query, CancellationToken.None);

        // Assert
        _unitOfWorkMock.Verify(x => x.StartScope(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallScope_GetStorage_WhenHandleIsCalled()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(query, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.GetStorage<IGetAllLoansStorage>(), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallStorage_GetAllLoansAsync_WhenHandleIsCalled()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(query, CancellationToken.None);

        // Assert
        _storageMock.Verify(
            x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallScope_Commit_AfterGettingLoans()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(query, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.Commit(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallMethods_InCorrectOrder()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        var loans = CreateLoansList();
        var callOrder = new List<string>();

        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("StartScope"))
            .ReturnsAsync(_scopeMock.Object);

        _scopeMock
            .Setup(x => x.GetStorage<IGetAllLoansStorage>())
            .Callback(() => callOrder.Add("GetStorage"))
            .Returns(_storageMock.Object);

        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("GetAllLoansAsync"))
            .ReturnsAsync(loans);

        _scopeMock
            .Setup(x => x.Commit(It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("Commit"))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(4, callOrder.Count);
        Assert.Equal("StartScope", callOrder[0]);
        Assert.Equal("GetStorage", callOrder[1]);
        Assert.Equal("GetAllLoansAsync", callOrder[2]);
        Assert.Equal("Commit", callOrder[3]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task DisposeScope_AfterHandleCompletes()
    {
        // Arrange
        var query = new GetAllLoansQuery();
        _storageMock
            .Setup(x => x.GetAllLoansAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(query, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.DisposeAsync(), Times.Once);
    }

    private static List<Loan.Domain.Models.Loan> CreateLoansList()
    {
        return new List<Loan.Domain.Models.Loan>
        {
            new Loan.Domain.Models.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 10000m,
                TermValue = 12,
                InterestValue = 5.5m,
                Status = LoanStatus.Published,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            },
            new Loan.Domain.Models.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 50000m,
                TermValue = 24,
                InterestValue = 10.0m,
                Status = LoanStatus.Published,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            },
            new Loan.Domain.Models.Loan
            {
                Number = Guid.NewGuid().ToString(),
                Amount = 100000m,
                TermValue = 36,
                InterestValue = 15.5m,
                Status = LoanStatus.Unpublished,
                CreatedAt = DateTimeOffset.UtcNow,
                ModifiedAt = DateTimeOffset.UtcNow
            }
        };
    }
}
