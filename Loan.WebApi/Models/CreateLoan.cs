namespace LoanWebApi.Models;

public record CreateLoan(
    decimal Amount,
    int TermValue,
    decimal InterestValue);