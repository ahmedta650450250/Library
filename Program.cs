namespace Library;
using System;
using System.Text.Json;
using System.IO;
using System.Linq;

class Program
{   
    
  
    static void Main(string[] args)
    { 
    /*
     BookValidator validator = new BookValidator();
     var book = new Book("", "sami", "3671234567838");
     var rule = new TitleNotEmptyRule();
     if(!rule.IsSatisfied(book))
       Console.WriteLine("pass");
     var result = validator.Validate(book);
     foreach(var error in result.Errors)
       Console.WriteLine(error);
     */
      var repo = new LibraryRepository();
      var logger = new ConsoleLogger();
      var settings = new LibrarySettings();
      var validator = new BookValidator();
      
      var manager = new LibraryManager(repo, logger, settings, validator);
      var b = new Book("", "david", "1234567891234");
      var admin = new Admin();
      manager.Login(admin);
      manager.AddBook(admin, b);
      
      
      
      
     
    
  
    }
        
}
