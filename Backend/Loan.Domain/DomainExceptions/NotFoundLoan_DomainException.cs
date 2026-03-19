namespace Loan.Domain.DomainExceptions;

public class NotFoundLoanDomainException(string data) : Exception(data);