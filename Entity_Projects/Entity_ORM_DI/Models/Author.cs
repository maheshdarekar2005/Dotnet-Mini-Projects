
using System.ComponentModel.DataAnnotations;

public class Author
{
    [Key]
    public int? AuthorId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public ICollection<Book>? Books { get; set; }
    public override string? ToString()
    {
        return $"AuthorId : {AuthorId}\t FirstName: {FirstName}\t LastName: {LastName}";
    }
}
