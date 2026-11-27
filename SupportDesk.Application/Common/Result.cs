namespace SupportDesk.Application.Common;

public interface IResultFactory<TSelf> where TSelf : Result
{
    static abstract TSelf CreateFailure(Error error);
}
public class Result
{
    protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }
}

public sealed class Result<T> : Result, IResultFactory<Result<T>>
{
    private readonly T? _value;

    private Result(T value) : base(true, null) => _value = value;
    private Result(Error error) : base(false, error) { }

    // قراءة القيمة من نتيجة فاشلة غلط برمجي، فبنرمي بدل ما نرجّع null بصمت
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot read Value from a failed result.");

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(Error error) => new(error);

    public static Result<T> CreateFailure(Error error) => Failure(error);
}