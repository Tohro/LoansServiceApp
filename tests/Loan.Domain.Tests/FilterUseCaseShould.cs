using Contract.Models;
using Loan.Domain.UseCases;
using Loan.Domain.UseCases.LoanOperations.FiltersQuery;
using Microsoft.Extensions.Logging;
using Moq;

namespace Loan.Domain.Tests;

public class FilterUseCaseShould
{
    private readonly Mock<ILogger<FilterUseCase>> _loggerMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUnitOfWorkScope> _scopeMock;
    private readonly Mock<IFilterStorage> _storageMock;
    private readonly FilterUseCase _useCase;

    public FilterUseCaseShould()
    {
        _loggerMock = new Mock<ILogger<FilterUseCase>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _scopeMock = new Mock<IUnitOfWorkScope>();
        _storageMock = new Mock<IFilterStorage>();

        // Setup UnitOfWork to return scope
        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_scopeMock.Object);

        // Setup scope to return storage
        _scopeMock
            .Setup(x => x.GetStorage<IFilterStorage>())
            .Returns(_storageMock.Object);

        _useCase = new FilterUseCase(_loggerMock.Object, _unitOfWorkMock.Object);
    }

    [Theory]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    [MemberData(nameof(GetValidFilterData))]
    public async Task FilterLoans_Successfully_WhenValidFiltersProvided(
        LoanStatus? status, decimal? minAmount, decimal? maxAmount, int? minTerm, int? maxTerm)
    {
        // Arrange
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);
        var expectedLoans = CreateLoansList();

        _storageMock
            .Setup(x => x.GetAllFilteredLoans(status, minAmount, maxAmount, minTerm, maxTerm, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedLoans);

        // Act
        var result = await _useCase.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Value);
        Assert.Equal(expectedLoans.Count(), result.Value.Count());
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task ReturnEmptyList_WhenNoLoansMatchFilter()
    {
        // Arrange
        var command = new FilterCommand(LoanStatus.Published, 1000000m, 2000000m, null, null);
        var emptyList = new List<Loan.Domain.Models.Loan>();

        _storageMock
            .Setup(x => x.GetAllFilteredLoans(
                It.IsAny<LoanStatus?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyList);

        // Act
        var result = await _useCase.Handle(command, CancellationToken.None);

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
        var command = new FilterCommand(null, null, null, null, null);
        _storageMock
            .Setup(x => x.GetAllFilteredLoans(
                It.IsAny<LoanStatus?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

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
        var command = new FilterCommand(null, null, null, null, null);
        _storageMock
            .Setup(x => x.GetAllFilteredLoans(
                It.IsAny<LoanStatus?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.GetStorage<IFilterStorage>(), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallStorage_GetAllFilteredLoans_WithCorrectParameters()
    {
        // Arrange
        var status = LoanStatus.Published;
        var minAmount = 5000m;
        var maxAmount = 50000m;
        var minTerm = 6;
        var maxTerm = 36;
        var command = new FilterCommand(status, minAmount, maxAmount, minTerm, maxTerm);

        _storageMock
            .Setup(x => x.GetAllFilteredLoans(
                It.IsAny<LoanStatus?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _storageMock.Verify(
            x => x.GetAllFilteredLoans(
                status,
                minAmount,
                maxAmount,
                minTerm,
                maxTerm,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallScope_Commit_AfterFiltering()
    {
        // Arrange
        var command = new FilterCommand(null, null, null, null, null);
        _storageMock
            .Setup(x => x.GetAllFilteredLoans(
                It.IsAny<LoanStatus?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.Commit(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task CallMethods_InCorrectOrder()
    {
        // Arrange
        var command = new FilterCommand(null, null, null, null, null);
        var loans = CreateLoansList();
        var callOrder = new List<string>();

        _unitOfWorkMock
            .Setup(x => x.StartScope(It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("StartScope"))
            .ReturnsAsync(_scopeMock.Object);

        _scopeMock
            .Setup(x => x.GetStorage<IFilterStorage>())
            .Callback(() => callOrder.Add("GetStorage"))
            .Returns(_storageMock.Object);

        _storageMock
            .Setup(x => x.GetAllFilteredLoans(
                It.IsAny<LoanStatus?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("GetAllFilteredLoans"))
            .ReturnsAsync(loans);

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
        Assert.Equal("GetAllFilteredLoans", callOrder[2]);
        Assert.Equal("Commit", callOrder[3]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Type", "UseCase")]
    public async Task DisposeScope_AfterHandleCompletes()
    {
        // Arrange
        var command = new FilterCommand(null, null, null, null, null);
        _storageMock
            .Setup(x => x.GetAllFilteredLoans(
                It.IsAny<LoanStatus?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Loan.Domain.Models.Loan>());

        // Act
        await _useCase.Handle(command, CancellationToken.None);

        // Assert
        _scopeMock.Verify(x => x.DisposeAsync(), Times.Once);
    }

    public static IEnumerable<object?[]> GetValidFilterData()
    {
        // Без фильтров
        yield return new object?[] { null, null, null, null, null };
        
        // Только статус
        yield return new object?[] { LoanStatus.Published, null, null, null, null };
        yield return new object?[] { LoanStatus.Unpublished, null, null, null, null };
        
        // Фильтр по сумме
        yield return new object?[] { null, 5000m, 50000m, null, null };
        yield return new object?[] { null, 10000m, null, null, null };
        yield return new object?[] { null, null, 100000m, null, null };
        
        // Фильтр по сроку
        yield return new object?[] { null, null, null, 6, 36 };
        yield return new object?[] { null, null, null, 12, null };
        yield return new object?[] { null, null, null, null, 24 };
        
        // Комбинированные фильтры
        yield return new object?[] { LoanStatus.Published, 5000m, 50000m, 6, 36 };
        yield return new object?[] { LoanStatus.Unpublished, 10000m, 100000m, 12, 48 };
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
