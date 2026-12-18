using Microsoft.EntityFrameworkCore;

public class BookService : IBookService
{
    private SampleContext sampleContext;
    public BookService(SampleContext sampleContext)
    {
        this.sampleContext=sampleContext;
    }
    public async Task<Book> AddAsync(Book book)
    {
        await sampleContext.Books.AddAsync(book);
        await sampleContext.SaveChangesAsync();
        return book;
    }

    public async Task<Book> DeleteAsync(int id)
    {
        var byid = await sampleContext.Books.FindAsync(id);
        if(byid != null)
        {
            sampleContext.Books.Remove(byid);
            await sampleContext.SaveChangesAsync();
            return byid;
        }
        return null;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await sampleContext.Books.ToListAsync();
    }

    public async Task<Book> GetByIdAsync(int id)
    {
        return await sampleContext.Books.FindAsync(id);
    }

    public async Task<Book> UpdateAsync(int id, Book updatebook)
    {
        if(id != updatebook.BookId)
        {
            return null;
        }
        var exebook = await sampleContext.Books.FindAsync(id);
        if(exebook != null)
        {
            sampleContext.Entry(exebook).CurrentValues.SetValues(updatebook);
            await sampleContext.SaveChangesAsync();
            return exebook;
        }
        return null;
    }
}