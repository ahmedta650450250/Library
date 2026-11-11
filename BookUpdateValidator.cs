using System;
using System.Collections.Generic;

namespace Library;

public class BookUpdateValidator : IValidator<Book>
{
  private readonly List<IValidationRule<Book>>_rules = new();
  public BookUpdateValidator()
  {
    _rules = new()
    {
      new TitleNotEmptyRule(),
      new TitleMinLengthRule(),
      new CopiesNonNegativeRule()
    };
  } 

    public ValidationResult Validate(Book book)
    {
      var result = new ValidationResult();
      
      foreach(var rule in _rules)
      {
        if(!rule.IsSatisfied(book))
          result.Errors.Add(rule.ErrorMessage);
      }
      return result;
    }
      
  }

