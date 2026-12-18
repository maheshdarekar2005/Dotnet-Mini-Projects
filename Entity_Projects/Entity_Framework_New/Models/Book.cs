using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Book
{
    [Key]
    public int BookId {get;set;}
    public String? Title{get;set;}
    public Author? Author {get;set;}
    public int? AuthorId {get;set;} // allow null values
    public int? Isbn {get;set;}
    public int? Price{get;set;}
    public int? No_Of_Pages{get;set;}



    // [ForeignKey ("abc")]
    // public int abc{get;set;}
}