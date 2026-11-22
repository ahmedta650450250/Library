using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Library;
using System.Text.Json;

namespace Library;

public class LibraryManager
{
    private readonly ILibraryRepository _repository;
    private readonly BorrowingService _borrowingservice;
    private readonly IValidator<Book> _bookValidator;
    
    public LibraryManager(ILibraryRepository repository, ILogger logger, LibrarySettings settings, IValidator<Book> validator)
    {
        _repository = repository;
        _borrowingservice = new BorrowingService(_repository, logger, settings);
        _bookValidator = validator;
    }
    public List<Book> Books => _repository.Books;
    public List<Admin> LoggedInAdmins => _repository.Admins;
    public List<User> LoggedInUsers => _repository.Users;
    public List<User> BlockedUsers => _repository.BlockedUsers;

    public void SaveToJson() => _repository.SaveToJson();
  
    public void LoadFromJson() => _repository.LoadFromJson();
    
    public void Login(Admin admin)
    {
        LoggedInAdmins.Add(admin);

        SaveToJson();
    }
    public void Login(User user)
    {
        LoggedInUsers.Add(user);

        SaveToJson();
    }

    private bool IsLoggedIn(Admin admin)
    {
        Admin a = LoggedInAdmins.FirstOrDefault(x => x.Name == admin.Name);

        if (a == null)
        {
            
            return false;
        }
        return true;
    }

    

    public void AddBook(Admin admin, Book book)
    {
        if (!IsLoggedIn(admin))
        {
            return;
        }
        var result = _bookValidator.Validate(book);
        if(!result.IsValid)
        {
          foreach(var error in result.Errors)
            Console.WriteLine(error);
          return;
        }
      
        Books.Add(book);
        _repository.SaveToJson();
    }
    
    
    public Result Borrow(User user, Book book)
    {
        return _borrowingservice.Borrow(user, book);
    }
    public Result<ReturnReceipt> ReturnBook(User user, Book book)
    {
        return _borrowingservice.ReturnBook(user, book);
    }
    
    


    
    



    
}
