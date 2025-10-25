namespace Loan.Domain.DomainExceptions;

internal class NotFoundLoanDomainException : Exception
{
    public NotFoundLoanDomainException(string data) : base(data){}

}