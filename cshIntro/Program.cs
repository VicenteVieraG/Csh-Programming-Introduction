namespace Program;

using System.Collections.Generic;

public static class Program
{
    private static readonly string Title = "Library Management System";
    private static readonly ushort MaxLibraryBooksLimit = 5;
    private static readonly ushort MaxBorrowedBooksLimit = 3;
    private static ushort BorrowedBooks;
    private static bool Exit = false;
    private static string? Input;
    private class Book
    {
        internal required string Title { get; init; }
        internal bool Borrowed = false;

        internal void Deconstruct(out string title, out bool borrowed) =>
            (title, borrowed) = (Title, Borrowed);
    };
    private static Dictionary<string, Book> Library = [];
    private static Book? AddBook(Book newBook)
    {
        if (IsLibraryFull()) return null;

        Library.Add(newBook.Title, newBook);
        return newBook;
    }
    private static string? RemoveBook(string title) {
        if (Library.TryGetValue(title, out var book) is not true)
        {
            PrintError($"The Book: {title} Does Not Exist", true);
            return null;
        }
        else if (book.Borrowed is true)
        {
            PrintError($"The Book: {title} is Borrowed In These Moments", true);
            return null;
        }
        else if (Library.Remove(title) is not true)
        {
            PrintError($"Error Removing Book: {title}", true);
            return null;
        }
        else return title;
    }
    private static void PrintBooks()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        foreach (var (_, (book, status)) in Library)
            Console.WriteLine($"- [{book}]: {(status ? "Borrowed" : "Available")}");
        Console.ResetColor();

        return;
    }
    private static Book? SearchBook(string title) =>
        Library.TryGetValue(title, out var book) ? book : null;
    private static Book? BorrowBook(string title)
    {
        if (Library.TryGetValue(title, out var book) is not true)
        {
            PrintError($"The Book: {title} Does Not Exist", true);
            return null;
        }
        else if (book.Borrowed is true)
        {
            PrintError($"The Book: {title} Is Already Borrowed", true);
            return null;
        }
        else if (BorrowedBooks >= MaxBorrowedBooksLimit)
        {
            PrintError("You Have Reached the Maximun Amount of Borrowed Books", true);
            return null;
        }
        else
        {
            book.Borrowed = true;
            BorrowedBooks++;

            return book;
        }
    }
    private static Book? CheckInBook(string title)
    {
        if (Library.TryGetValue(title, out var book) is not true)
        {
            PrintError($"The Book: {title} Does Not Exist", true);
            return null;
        }
        else if (book.Borrowed is not true)
        {
            PrintError($"The Book: Is Not Borrowed", true);
            return null;
        }
        else
        {
            book.Borrowed = false;
            BorrowedBooks--;

            return book;
        }
    }
    private static bool IsLibraryFull() => Library.Count >= MaxLibraryBooksLimit;
    private static bool InputValidation()
    {
        if (string.IsNullOrEmpty(Input) || string.IsNullOrWhiteSpace(Input)) return false;
        else return true;
    }
    private static void ReadNonNullInput() {
        Input = Console.ReadLine();
        while (InputValidation() is not true)
        {
            PrintError("Write a Non-Empty Book's Title");
            Input = Console.ReadLine();
        }

        return;
    }
    private static void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=======Select an Option from the Menu=======");
        Console.ForegroundColor = ConsoleColor.Blue;

        Console.WriteLine("- [1]: Add a Book");
        Console.WriteLine("- [2]: Remove a Book");
        Console.WriteLine("- [3]: Find a Book");
        Console.WriteLine("- [4]: Borrow a Book");
        Console.WriteLine("- [5]: Check-In a Borrowed Book");
        Console.WriteLine("- [6]: List Available Books");
        Console.WriteLine("- [7]: Exit");
        Console.ResetColor();

        return;
    }
    private static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("==========" + message + "==========");
        Console.ResetColor();

        return;
    }
    private static void PrintSuccess(string message, bool clearScreen)
    {
        if (clearScreen is true) Console.Clear();
        PrintSuccess(message);

        return;
    }
    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("==========" + message + "==========");
        Console.ResetColor();

        return;
    }
    private static void PrintError(string message, bool clearScreen)
    {
        if (clearScreen is true) Console.Clear();
        PrintError(message);

        return;
    }
    private static void PrintTitle(string title)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=========" + title + "=========");
        Console.ResetColor();

        return;
    }
    private static void PrintInstruction(string instruction)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("--------" + instruction + "--------");
        Console.ResetColor();

        return;
    }
    public static void Main()
    {
        Console.Title = Title;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("~~~~~~~~Welcome~~~~~~~~");
        Console.ResetColor();

        do
        {
            PrintMenu();

            Input = Console.ReadLine();
            if (InputValidation() is not true)
            {
                PrintError("Select a Non-Empty Valid Menu Option", true);
                continue;
            }

            if (ushort.TryParse(Input, out ushort MenuSelection))
                switch (MenuSelection)
                {
                    case 1:
                        PrintTitle("Add a Book");
                        PrintInstruction("Type a Book's Title");
                        ReadNonNullInput();

                        Book? newBook = AddBook(new(){ Title = Input! });
                        if (newBook is null) PrintError("Can not add more than 5 books", true);
                        else PrintSuccess($"New Book: {newBook.Title} Added Successfully", true);

                        break;
                    case 2:
                        PrintTitle("Delete Book");
                        PrintInstruction("Select a Book's Title to Delete");
                        PrintBooks();
                        ReadNonNullInput();

                        string? removedBook = RemoveBook(Input!);
                        if (removedBook is not null) PrintSuccess($"Book: {removedBook} Removed Successfully");

                        break;
                    case 3:
                        PrintTitle("Find a Book");
                        PrintInstruction("Type a Book's Title to Search");
                        ReadNonNullInput();

                        Book? fetchedBook = SearchBook(Input!);
                        if (fetchedBook is not null)
                            PrintSuccess($"Book {fetchedBook.Title} Is {(fetchedBook.Borrowed is not true ? "Available" : "Not Available")}", true);
                        else PrintError($"Book {Input} Does Not Exist", true);

                        break;
                    case 4:
                        PrintTitle("Borrow a Book");
                        PrintInstruction("Enter a Book's Name to Borrow");
                        PrintBooks();
                        ReadNonNullInput();

                        Book? borrowedBook = BorrowBook(Input!);
                        if (borrowedBook is not null) PrintSuccess($"Book {borrowedBook.Title} Borrowed Successfully", true);

                        break;
                    case 5:
                        PrintTitle("Check-In a Book");
                        PrintInstruction("Enter a Book Name to Check-In");
                        PrintBooks();
                        ReadNonNullInput();

                        Book? checkedInBook = CheckInBook(Input!);
                        if (checkedInBook is not null) PrintSuccess($"Book: {checkedInBook.Title} Checked-In Successfully", true);

                        break;
                    case 6: Console.Clear(); PrintBooks(); break;
                    case 7: Exit = true; break;
                    default: PrintError("Select a Valid Menu Option", true); break;
                }
            else PrintError("Select Only a Valid Number from the Menu", true);
        } while (Exit is false);
    }
}