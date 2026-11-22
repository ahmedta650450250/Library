using System;

namespace Library;

public sealed class Result<T> : Result
{
  public T? Value { get; }

  private Result(T value) : base(true, null) => Value = value;
  private Result(Error error) : base (false, error) => Value = default;
  
  public static Result<T> Success(T value) => new Result<T>(value);
  public static Result<T> Failure(Error error) => new Result<T>(error);

  public static Result<T> Validation(string message, string code = ErrorCodes.ValidationFailed) => Failure(new Error(code, message, ErrorType.Validation));
  public static Result<T> Unautharized(string message, string code = ErrorCodes.UserNotLoggedIn) => Failure( new Error (code, message, ErrorType.Unautharized ));
  public static Result<T> Forbidden(string message, string code = ErrorCodes.UserBlocked) => Failure( new Error(code, message, ErrorType.Forbidden));
  public static Result<T> NotFound(string message, string code = ErrorCodes.BookNotFound) => Failure( new Error(code, message, ErrorType.NotFound));
  public static Result<T> Conflict(string message, string code = ErrorCodes.BookReserved) => Failure( new Error (code, message, ErrorType.Conflict));
  public static Result<T> BusinessRule(string message, string code) => Failure (new Error(code, message, ErrorType.BusinessRule));
  public static Result<T> Infrastructure(string message, string code = ErrorCodes.UnexpectedError) => Failure(new Error (code, message, ErrorType.NotFound));
    
}
