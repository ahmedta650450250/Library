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
        var user = new User("taleb", UserType.Regular);
        var admin = new Admin();

        var b2 = new Book("fsuuf", "uifhdvsjo", "1234567891236");
        var b3 = new Book("fseef", "uikndvsjo", "1234567891235");
        var b4 = new Book("fsoof", "uifhdvsjo", "1234567891234");
        var b5 = new Book("fsaaf", "uifhdvsjo", "1234567891233");

        var r2 = new BorrowRecord { Book = b2, BorrowDate = DateTime.Now.AddDays(-17), DueDate = DateTime.Now.AddDays(-14) };
        var r3 = new BorrowRecord { Book = b3, BorrowDate = DateTime.Now.AddDays(-17), DueDate = DateTime.Now.AddDays(-14) };
        var r4 = new BorrowRecord { Book = b4, BorrowDate = DateTime.Now.AddDays(-17), DueDate = DateTime.Now.AddDays(-14) };
        var r5 = new BorrowRecord { Book = b5, BorrowDate = DateTime.Now.AddDays(-17), DueDate = DateTime.Now.AddDays(-14) };



        user.BorrowedBooks.Add(r2);
        user.BorrowedBooks.Add(r3);
        user.BorrowedBooks.Add(r4);
        user.BorrowedBooks.Add(r5);


        manager.Login(admin);
        manager.Login(user);

        manager.AddBook(admin, b);
        var result = manager.Borrow(user, b);

     
        Console.WriteLine($"Borrow result: {result.IsSuccess}");
        Console.WriteLine($"Errors: {result.Error}");

        
        


        Console.ReadLine();








    }

    

    public Result<T> RetryOnInfrastructure<T>(Func<Result<T>> operation, int attempts = 3)
    {
        Result<T> lastResult = null!;
        for (int i = 0; i < attempts; i++)
        {
            lastResult = operation();
            if (lastResult.IsSuccess) return lastResult;
            if (lastResult.Error!.Type != ErrorType.Infrastructure) return lastResult;
            // أعد المحاولة
        }
        return lastResult;
    }

    // الاستخدام
   // var result = RetryOnInfrastructure(() => service.ReturnBook(user, book));


}
