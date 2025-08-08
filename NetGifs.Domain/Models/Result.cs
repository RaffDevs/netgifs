using NetGifs.Domain.Models;

namespace NetGifs.Infra.Models;

public class Result<T>
{
    public T? Value { get; }
    public List<NetGifsError> Errors { get; } = [];
    public Exception? InnerException { get; }
    public bool IsSuccess => Errors.Count == 0;

    protected Result(T? value, NetGifsError? error, Exception? innerException)
    {
        Value = value;
        InnerException = innerException;
        if (error != null)
            Errors.Add(error);
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value, null, null);
    }

    public static Result<T> Failure(NetGifsError error, Exception? exception)
    {
        return new Result<T>(default, error, exception);
    }
}