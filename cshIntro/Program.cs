namespace Program;

using System.Collections.Generic;

public static class Program
{
    private static readonly string Title = "Library Management System";
    private static readonly ushort MaxBooks = 2;
    private static bool Exit = false;
    private static string? Input;
    private static Dictionary<string, string> Library = [];
    private static string? AddBook(string book)
    {
        if (IsLibraryFull()) return null;

        Library.Add(book, book);
        return book;
    }
    private static bool IsLibraryFull() => Library.Count >= MaxBooks;
    private static bool InputValidation()
    {
        if (string.IsNullOrEmpty(Input) || string.IsNullOrWhiteSpace(Input)) return false;
        else return true;
    }
    private static void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=======Select an Option from the Menu=======");
        Console.ForegroundColor = ConsoleColor.Blue;

        Console.WriteLine("- [1]: Add a Book");
        Console.WriteLine("- [2]: Remove a Book");
        Console.WriteLine("- [3]: List Available Books");
        Console.WriteLine("- [4]: Find a Book");
        Console.WriteLine("- [5]: Borrow a Book");
        Console.WriteLine("- [6]: Check-In a Borrowed Book");
        Console.WriteLine("- [7]: Exit");
        Console.ResetColor();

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
                        PrintInstruction("Type the Book's Name");

                        Input = Console.ReadLine();
                        while (InputValidation() is not true)
                        {
                            PrintError("Write a Non-Empty Book's Name");
                            Input = Console.ReadLine();
                        }

                        string? newBook = AddBook(Input!);
                        if (newBook is null) PrintError("Can not add more than 5 books", true);
                        else PrintTitle($"New Book: {newBook} Added Successfully");

                        break;
                    case 2: break;
                    case 3: break;
                    case 4: break;
                    case 5: break;
                    case 6: break;
                    case 7: Exit = true; break;
                    default: PrintError("Select a Valid Menu Option", true); break;
                }
            else PrintError("Select Only a Valid Number from the Menu", true);
        } while (Exit is false);
    }
}