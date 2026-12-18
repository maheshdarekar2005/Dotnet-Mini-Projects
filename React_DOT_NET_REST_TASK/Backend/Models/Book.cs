using System.ComponentModel.DataAnnotations;

public class Book
{
    public int BookId{get;set;}
    [MaxLength(25)]
    [MinLength(6,ErrorMessage ="Title must be at least 6 characters")]
    public String? Title{get;set;}
    public int AuthorId{get;set;}
    [Required(ErrorMessage ="ISBN Required")]
    public String? Isbn{get;set;}
}