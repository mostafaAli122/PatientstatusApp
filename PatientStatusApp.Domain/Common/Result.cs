namespace PatientStatusApp.Domain.Common;

public sealed record Result(bool IsSuccess, string Message)
{
    public static Result Success(string message = "Success") => new(true, message);

    public static Result Failure(string message) => new(false, message);
}

public sealed record Result<T>(bool IsSuccess, string Message, T? Value)
{
    public static Result<T> Success(T value, string message = "Success") => new(true, message, value);

    public static Result<T> Failure(string message) => new(false, message, default);
}
