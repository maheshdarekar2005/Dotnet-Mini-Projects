using Microsoft.EntityFrameworkCore;

internal class MySqlService : IMySqlRepository
{
    SampleContext db;
    public MySqlService(SampleContext context)
    {
        db = context;
    }

    public Book AddBook(Book book)
    {
        db.Books.Add(book);
        db.SaveChanges();
        return book;
        /* Other two syntax =
        db.Add(book)
        db.Add.<book>(book)*/
    }

    public Book Delete(Book book)
    {
        throw new NotImplementedException();
    }

    public List<Book> GetAll()
    {
        return db.Books.Include(x => x.Author).ToList();
    }

    public Book? GetByAdd(int id)
    {
        return db.Books.SingleOrDefault(x => x.BookId == id);
    }

    public Book Modify(Book book)
    {
        throw new NotImplementedException();
    }
}