using System;
using Entity_Framework.Service;
using Entity_Framework.Models;
using System.Collections;
class Program
{
    
    private static void Main(String[] args)
    {
        BookService bookService = new BookService();
        // bookService.AddMany();
        // bookService.AddBook(new Book
        // {
        //    Title = "Harry Potter And The Cursed Child",
        //    AuthorId = 2 
        // });
        // bookService.RemoveBook(8);
        // IEnumerable<Book> list = bookService.Display();
        // foreach(var i in list)
        // {
        //     Console.WriteLine(i);
        // }
        bookService.DeleteAuth(1);

        // bookService.UpdateBook("Harry Potter And The Cursed Child Part 2",19);
        // bookService.Display("Harry Potter And The Philosophers Stone");
        // bookService.UpdateBook1(20,new Book
        // {
        //    Title = " Harry Potter And The Cursed Child Part 69" ,
        //    AuthorId = 2,
        //    BookId = 23
        // });
    }
}