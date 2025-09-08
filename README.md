Library Management System
=====================================
Vicente Javier Viera Guizar

This is the final project for the Microsoft certification course: *Introduction Programming With C#*

Objective
-----------------------
Create a simple library management system that stores up to five book titles using string variables. The system will allow users to add new books, remove a book, and display the list of available books.

Problem Statement
------------------------
Imagine you're a librarian managing a small collection of five books. You need a program that allows you to:

- Add books to the collection.
- Remove a book by its title.
- Display the current list of books available in the library.

Features
-------------------------
1. ### Add a Book:
    - Add a new book to the library. The maximun number of books that the library can handle is five. If the user adds a new book with the library already containing five books, the book will not be added and an error message will be printed to the user.
2. ### Remove a Book:
    - Ask the user to input the title of the book they want to remove. Check if the title exists in the collection and, if found, remove the corresponding book from the library. If the book is not found or the book is borrowed, the program will show and error message to the user.
3. ### Display the List of Books:
    - Print out the list of books currently in the library, showing only the non-empty book slots.
4. ### Search a Book:
   - Prompt the user to input a book title to search for. If the book is found, display a message indicating it is available. If the book is not found, display a message that it’s not in the collection.
5. ### Borrow a Book:
    - Prompt the user to input a Book title to borrow. If the book is in the library, the status of the book will change to borrowed else case, an error message will be shown to the user.
6. ### Limit Borrowing:
    - Add a feature that tracks how many books a user has borrowed. Limit the number of books to 3 at a time. If the user tries to borrow more than three books at the time, the system will not allow it and will display an error message to the user.
7. ### Check-in a borrowed book:
    - Add a feature that enables the user to check in a book that has been checked out.
8. ### Loop Indefinitely:
    - Continuously prompt the user to choose whether they want to add or remove a book, or exit the program. If the user chooses to exit, break the loop and end the program.
9.  ### Handle Invalid Inputs:
    - If the user enters an invalid action (neither "add" nor "remove"), inform them and prompt again.
10. ### Conditional Actions:
    -  Only allow adding books if there are empty slots. Only allow removing books if there are books in the library.