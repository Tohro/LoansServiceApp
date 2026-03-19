namespace Loan.Domain.UseCases;

public class Result<T>
{
    public bool Success { get; }
    public T? Value { get; }
    public Exception? errorException { get; }
    private Result(bool success, T? value = default)
    {
        Success = success;
        Value = value;
    }
    
    private Result(bool success, Exception error, T? value = default)
    {
        Success = success;
        Value = value;
        errorException = error;
    }

    public static Result<T> Ok(T value) =>
        new Result<T>(true, value);

    public static Result<T> Fail(Exception error) => new Result<T>(false, error );
}