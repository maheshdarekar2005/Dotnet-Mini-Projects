
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

public class SampleContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySQL(@"Server=localhost;Database=Book_ORM_DI;User=root;Password=Mahesh@112005")
        .LogTo(Console.WriteLine,Microsoft.Extensions.Logging.LogLevel.Information)
        .EnableSensitiveDataLogging();
    }
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
}
