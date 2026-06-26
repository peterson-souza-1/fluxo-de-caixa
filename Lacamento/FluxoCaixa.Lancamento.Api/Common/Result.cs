namespace FluxoCaixa.Lancamento.Api.Common;

public enum ResultStatus
{
    Success,
    ValidationError,
    Conflict,
    BusinessError
}

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? Error { get; }
    public ResultStatus Status { get; }

    protected Result(bool isSuccess, string? error, ResultStatus status)
    {
        IsSuccess = isSuccess;
        Error = error;
        Status = status;
    }

    public static Result Ok() => new Result(true, null, ResultStatus.Success);
    public static Result Fail(string error, ResultStatus status = ResultStatus.BusinessError) => new Result(false, error, status);
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value)
        : base(true, null, ResultStatus.Success)
    {
        _value = value;
    }

    private Result(string error, ResultStatus status)
        : base(false, error, status)
    {
        _value = default;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access Value on a failed Result.");

    public static Result<T> Ok(T value) => new Result<T>(value);
    public new static Result<T> Fail(string error, ResultStatus status = ResultStatus.BusinessError) => new Result<T>(error, status);
}
