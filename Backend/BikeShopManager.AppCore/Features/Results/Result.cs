using BikeShopManager.AppCore.Features.Errors;

namespace BikeShopManager.AppCore.Features.Results;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    /// <summary>
    /// The exception behind an Error.Exception failure, for the logs only (logged by the dispatcher).
    /// Never sent to the client : Error carries a generic message.
    /// </summary>
    public Exception? Exception { get; }

    public static implicit operator Result(Error error)
    {
        return Failure(error);
    }

    public static implicit operator Result(Exception exception)
    {
        return new Result(false, Error.Exception, exception);
    }

    public static Result Success()
    {
        return new Result(true, Error.None);
    }

    public static Result Failure(Error error)
    {
        if (string.IsNullOrWhiteSpace(error.Code))
            throw new ArgumentException("Code cannot be null or empty !");

        if (string.IsNullOrWhiteSpace(error.Message))
            throw new ArgumentException("Message cannot be null or empty !");

        return new Result(false, error);
    }

    private Result(bool isSuccess, Error error, Exception? exception = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        Exception = exception;
    }
}

public class Result<TResult>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }
    public TResult Data { get; }

    /// <inheritdoc cref="Result.Exception"/>
    public Exception? Exception { get; }

    public static implicit operator Result<TResult>(Error error)
    {
        return Failure(error);
    }

    public static implicit operator Result<TResult>(Exception exception)
    {
        return new Result<TResult>(false, Error.Exception, exception: exception);
    }

    public static implicit operator Result<TResult>(TResult data)
    {
        return Success(data);
    }

    public static Result<TResult> Success(TResult data)
    {
        if (data is null)
            return new Result<TResult>(false, Error.Null);

        return new Result<TResult>(true, Error.None, data);
    }

    public static Result<TResult> Failure(Error error)
    {
        if (string.IsNullOrWhiteSpace(error.Code))
            throw new ArgumentException("Code cannot be null or empty !");

        if (string.IsNullOrWhiteSpace(error.Message))
            throw new ArgumentException("Message cannot be null or empty !");

        return new Result<TResult>(false, error);
    }

    private Result(
        bool isSuccess,
        Error error,
        TResult data = default!,
        Exception? exception = null
    )
    {
        IsSuccess = isSuccess;
        Error = error;
        Data = data;
        Exception = exception;
    }
}
