using System;

namespace Library;

public interface IValidator<T>
{
  ValidationResult Validate(T entity);
}
