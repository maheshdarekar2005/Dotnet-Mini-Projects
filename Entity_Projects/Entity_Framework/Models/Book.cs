using System.ComponentModel.DataAnnotations;

namespace Entity_Framework.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public Author Author { get; set; } = null!;
        public int AuthorId { get; set; }

        public override string ToString()
        {
            return $"BookId: {BookId} || Title: {Title} || Author || {Author}";
        }
    }
}