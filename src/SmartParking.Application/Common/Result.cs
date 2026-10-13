namespace SmartParking.Application.Common;

public class Result
{
    public bool Ok { get; init; }
    public string Message { get; init; } = "";

    public static Result Success(string message = "") => new() { Ok = true, Message = message };
    public static Result Fail(string message) => new() { Ok = false, Message = message };
}

public class Result<T> : Result
{
    public T? Value { get; init; }

    public static Result<T> Success(T value, string message = "") => new() { Ok = true, Value = value, Message = message };
    public static new Result<T> Fail(string message) => new() { Ok = false, Message = message };
}
