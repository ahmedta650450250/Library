using System;

namespace Library;

public class TitleNotEmptyRule : IValidationRule<Book>
{
  public string ErrorMessage => "Title is required";
  public bool IsSatisfied(Book book) => !string.IsNullOrWhiteSpace(book.Title);
}
