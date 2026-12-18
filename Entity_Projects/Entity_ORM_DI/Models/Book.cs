
using System.ComponentModel.DataAnnotations;

public class Book
{
    [Key]
    public int? BookId { get; set; }
    public string? Title { get; set; }
    public Author? Author { get; set; }
    public int? AuthorId { get; set; }
    public override string? ToString()
    {
        return $"Book Id: {BookId}\t Title: {Title}\t Author: {Author?.FirstName} {Author?.LastName}";
    }
}
