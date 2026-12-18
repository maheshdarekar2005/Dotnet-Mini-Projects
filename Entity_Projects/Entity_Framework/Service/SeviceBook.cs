using System.Collections.Generic;
using Entity_Framework.Repository;
using Entity_Framework.Models;
using Microsoft.EntityFrameworkCore;
using System;
namespace Entity_Framework.Service
{
    public class BookService
    {
        private readonly SampleContext db;
        internal BookService()
        {
            db = new SampleContext();
        }
        public void AddMany()
        {
            var author = new Author
            {
                FirstName = "Joanne",
                LastName = "Rowling",
                Books = new List<Book>
                {
                    new Book{Title = "Harry Potter And The Philosophers Stone"},
                    new Book{Title = "Harry Potter And Chambers Of Secters"},
                    new Book{Title = "Harry Potter And Prisoners Of Azkaban"},
                    new Book{Title = "Harry Potter And Goblet Of Fire"},
                    new Book{Title = "Harry Potter And Order Of Pheonix"},
                    new Book{Title = "Harry Potter And Half Blood Prince"},
                    new Book{Title = "Harry Potter And The Deathly Hollows"}
                }
            };
            db.Add(author);
            db.SaveChanges();
        }
        public void AddBook(Book obj)
        {
            db.Add(obj);
            db.SaveChanges();
        }
        public void RemoveBook(int Id)
        {
            Book? book = db.Books.FirstOrDefault(x => x.BookId == Id);
            if (book != null)
            {
                db.Remove(book); // Book Deleted
                db.SaveChanges();
            }
        }

        public IEnumerable<Book> Display()
        {
            return db.Books.Include((a) => a.Author).ToList<Book>();
        }
        public void DeleteAuth(int id)
        {
            var auth = db.Authors.SingleOrDefault((a) => a.AuthorId == id);
            if (auth != null)
            {
                db.Remove(auth);
                db.SaveChanges();
                Console.WriteLine("Author Deleted Successfully");
            }
            else
            {
                Console.WriteLine("Author Not Found");
            }
        }
        public void UpdateBook(String title, int id)
        {
            // db = new SampleContext();
            var checkBook = db.Books.Find(id);
            if (checkBook != null)
            {
                checkBook.Title = title;
                db.SaveChanges();
                Console.WriteLine("Book Updated Successfully");
            }
            else
            {
                Console.WriteLine("Book Not Found");
            }
        }
        public void UpdateBook1(int id, Book obj)
        {
            Book? b = db.Books.SingleOrDefault((b) => b.BookId == id);
            if (b != null)
            {
                // b.BookId = obj.BookId;
                // b.Title = obj.Title;
                db.Entry(b).State = EntityState.Detached;
            }
            db.Update(obj);
            db.SaveChanges();
        }
        public void Display(string title)
        {
            FormattableString sql = $"SELECT * FROM Books WHERE Title = {title}";
            var book = db.Books.FromSql(sql).FirstOrDefault();
            Console.Write(book?.Title);

            var books = db.Books.FromSql($"CALL GetMostPopularBooks ({title})").ToList();
            foreach (var b in books)
                Console.WriteLine(b.Title);
        }
    }
}