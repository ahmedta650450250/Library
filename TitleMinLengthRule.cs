using System;

namespace Library;

public class TitleMinLengthRule : IValidationRule<Book>
{
  public string ErrorMessage => "Title must be at least 3 characters";
  public bool IsSatisfied(Book book) => string.IsNullOrWhiteSpace(book.Title) || book.Title.Length >= 3;
}  