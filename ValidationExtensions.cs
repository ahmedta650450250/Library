using System;

namespace Library;

public static class ValidationExtensions
{
	
	public static Result<T> ToResult<T>(this ValidationResult validation, T value)
    {
        if (validation.IsValid)
            return Result<T>.Success(value);
        
        var message = string.Join("; ", validation.Errors);
        return Result<T>.Validation(message);
    }


    public static Result ToResult(this ValidationResult validation)
    {
        if (validation.IsValid)
            return Result.Success();

        var message = string.Join("; ", validation.Errors);
        return Result.Validation(message);
      
    }
}

