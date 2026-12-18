using Microsoft.Extensions.DependencyInjection;

internal class Program
{
    private static BookControllerDemo? ControllerObj;
    private static void Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddTransient<IMySqlRepository,MySqlService>();
        services.AddTransient<BookControllerDemo>();
        services.AddTransient<SampleContext>();

        var serviceProvider = services.BuildServiceProvider();

        ControllerObj = serviceProvider.GetService<BookControllerDemo>();

        Book b1 = new Book()
        {
            Title = "Java",
            AuthorId = 1  
        };
        // ControllerObj.Add(b1);
        Book b2 = new Book()
        {
            AuthorId = 1,
            Title = "C++"  
        };
        // ControllerObj.Add(b2);

        List<Book>?booklist = ControllerObj?.GetallBooks();
        foreach(var i in booklist)
        {
            Console.WriteLine(i);
        }
    }
}