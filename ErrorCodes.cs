using System;

namespace Library;

public class ErrorCodes
{
    public const string UserNotLoggedIn = "USER_NOT_LOGGED_IN";
    public const string UserBlocked     = "USER_BLOCKED";
    public const string UserHasOverdue  = "USER_HAS_OVERDUE";
    public const string UserNotFound    = "USER_NOT_FOUND";

    // ===== Book =====
    public const string BookNotFound     = "BOOK_NOT_FOUND";
    public const string BookNotAvailable = "BOOK_NOT_AVAILABLE";
    public const string BookReserved     = "BOOK_RESERVED";
    public const string BookNotBorrowed  = "BOOK_NOT_BORROWED";
    public const string BookDamaged      = "BOOK_DAMAGED";

    // ===== Borrowing =====
    public const string BorrowLimitReached = "BORROW_LIMIT_REACHED";

    // ===== Infrastructure =====
    public const string SaveFailed       = "SAVE_FAILED";
    public const string LoadFailed       = "LOAD_FAILED";
    public const string UnexpectedError  = "UNEXPECTED_ERROR";

    // ===== Validation =====
    public const string ValidationFailed = "VALIDATION_FAILED";
}

