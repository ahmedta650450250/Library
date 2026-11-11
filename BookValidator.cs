using System;
using System.Collections.Generic;

namespace Library;

public class BookValidator : IValidator<Book>
{
  public List<IValidationRule<Book>> Rules = new List<IValidationRule<Book>>
  {
    new TitleNotEmptyRule(),
    new AuthorNotEmptyRule(),
    new IsbnMustbe13DigitsRule(),
    new CopiesNonNegativeRule(),
    new TitleMinLengthRule()
  };
  public ValidationResult Validate(Book book)
  {
    ValidationResult result = new ValidationResult();
    foreach(var rule in Rules)
    {
      if(!rule.IsSatisfied(book))
      result.AddError(rule.ErrorMessage);
    }
    return result;
  }
}
