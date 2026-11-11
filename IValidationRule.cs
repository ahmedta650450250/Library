using System;

namespace Library;

public interface IValidationRule<T>
{
  string ErrorMessage { get; }
  bool IsSatisfied(T entity);
}
