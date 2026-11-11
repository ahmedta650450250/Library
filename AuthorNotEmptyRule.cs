using System;

namespace Library;

public class AuthorNotEmptyRule : IValidationRule<Book>
{
  public string ErrorMessage => "Author is required";
  public bool IsSatisfied(Book book) => !string.IsNullOrWhiteSpace(book.Author);
}
