internal class BookControllerDemo
{
    IMySqlRepository? Service;
    public BookControllerDemo(IMySqlRepository? Service)
    {
        this.Service = Service;
    }
    public Book? Add(Book book)
    {
        Service?.AddBook(book);
        return book;
    }
    public List<Book>? GetallBooks()
    {
        return Service?.GetAll();
    }
    public Book? GetBook(int id)
    {
        return Service?.GetByAdd(id);
    }
    /*public Book Delete(int id)
    {
        Book b = Service.Delete(id);
        return b;
    }*/
}