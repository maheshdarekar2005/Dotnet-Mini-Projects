public interface IBookService
{
    Task<Book>AddAsync(Book book);
    Task<Book>GetByIdAsync(int id);
    Task<List<Book>>GetAllAsync();
    Task<Book>UpdateAsync(int id,Book updatebook);
    Task<Book>DeleteAsync(int id);
}