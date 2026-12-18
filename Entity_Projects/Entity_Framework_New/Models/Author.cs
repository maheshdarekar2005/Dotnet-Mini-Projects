using System.ComponentModel.DataAnnotations;

public class Author
{
    [Key]
    public int AuthorId {get;set;}
    public String? FirstName{get;set;}
    public String? LastName{get;set;}
    public ICollection<Book>Books{get;set;} = new List<Book>();
}