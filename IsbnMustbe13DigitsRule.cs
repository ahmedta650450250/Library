using System;
using System.Linq;

namespace Library;

public class IsbnMustbe13DigitsRule : IValidationRule<Book>
{
  public string ErrorMessage => "ISBN Must be 13 digits exactly";
  public bool IsSatisfied(Book book) => !string.IsNullOrWhiteSpace(book.ISBN) && book.ISBN.Length == 13 && book.ISBN.All(char.IsDigit);
}
