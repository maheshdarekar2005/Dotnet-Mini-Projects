using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entity_Framework.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public ICollection<Book> Books { get; set; } = new List<Book>();
        public override string ToString()
        {
            return $"FirstName: {FirstName} || LastName: {LastName}";
        }
    }
}