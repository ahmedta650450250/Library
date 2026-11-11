using System;

namespace Library;

public class CopiesNonNegativeRule : IValidationRule<Book>
{
  public string ErrorMessage => "Copies must be positive";
  public bool IsSatisfied(Book book) => book.AvailableCopies >= 0;
}
