namespace Kode.Application.Common.Models;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string[] Errors { get; }

    protected Result(bool isSuccess, string[] errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public static Result Success() => new(true, Array.Empty<string>());
    public static Result Failure(params string[] errors) => new(false, errors);
    public static Result<T> Success<T>(T value) => new(value, true, Array.Empty<string>());
    public static Result<T> Failure<T>(params string[] errors) => new(default, false, errors);
}

public class Result<T> : Result
{
    public T? Value { get; }

    protected internal Result(T? value, bool isSuccess, string[] errors)
        : base(isSuccess, errors)
    {
        Value = value;
    }
}
