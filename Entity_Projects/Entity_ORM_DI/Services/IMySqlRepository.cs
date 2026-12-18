internal interface IMySqlRepository
{
    List<Book>GetAll();
    Book GetByAdd(int id);
    Book AddBook(Book book);
    Book Delete(Book book);
    Book Modify(Book book);
}