using System;

namespace Library;

public class Result
{
  p ublic bool IsSuccess { get; }
  public Error? Error { get; }

  protected Result(bool isSuccess, Error? error)
  {
    IsSuccess = isSuccess;
    Error = error;
  }

  public static Result Success() => new Result(true, null);
  public static Result Failure(Error error) => new Result(false, error);

  
  public static Result Validation(string message, string code = ErrorCodes.ValidationFailed) => Failure(new Error(code, message, ErrorType.Validation));
  public static Result Unautharized(string message, string code = ErrorCodes.UserNotLoggedIn) => Failure( new Error (code, message, ErrorType.Unautharized ));
  public static Result Forbidden(string message, string code = ErrorCodes.UserBlocked) => Failure( new Error(code, message, ErrorType.Forbidden));
  public static Result NotFound(string message, string code = ErrorCodes.BookNotFound) => Failure( new Error(code, message, ErrorType.NotFound));
  public static Result Conflict(string message, string code = ErrorCodes.BookReserved) => Failure( new Error (code, message, ErrorType.Conflict));
  public static result BusinessRule(string message, string code) => Failure (new Error(code, message, ErrorType.BusinessRule));
  public static Result Infrastructure(string message, string code = ErrorCodes.UnexpectedError) => Failure(new Error (code, message, ErrorType.NotFound));
    

  
}
