using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zairo.Application.Common;

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    protected Result(bool ok, string? error) { IsSuccess = ok; Error = error; }
    public static Result Success() => new(true, null);
    public static Result Fail(string error) => new(false, error);
}

public sealed class Result<T> : Result
{
    public T? Value { get; }
    private Result(bool ok, string? error, T? value) : base(ok, error) { Value = value; }
    public static Result<T> Ok(T value) => new(true, null, value);
    public static new Result<T> Fail(string error) => new(false, error, default);
}
