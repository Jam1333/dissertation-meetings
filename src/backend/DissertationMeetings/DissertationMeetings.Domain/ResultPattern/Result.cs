namespace DissertationMeetings.Domain.ResultPattern;

public class Result<T>
{
    public T Value { get; init; } = default!;
    public Error Error { get; init; } = default!;

    public bool IsSuccess { get; init; }
    public bool IsFailure { get; init; }

    public Result(T value)
    {
        Value = value;
        IsSuccess = true;
    }

    public Result(Error error)
    {
        Error = error;
        IsFailure = true;
    }

    public static implicit operator Result<T>(Error error)
    {
        return new Result<T>(error);
    }

    public static implicit operator Result<T>(T value)
    {
        return new Result<T>(value);
    }

    public static Result<TValue> FromValue<TValue>(TValue value)
    {
        return new Result<TValue>(value);
    }

    public static Result<TValue> FromError<TValue>(Error error)
    {
        return new Result<TValue>(error);
    }
}
