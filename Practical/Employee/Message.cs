public class Message
{
    public void Email(string name,double salary)
    {
        Console.WriteLine("Email-----");
        Console.WriteLine($"Salary {salary} given to the {name}");
    }
    public void SMS(string name,double salary)
    {
        Console.WriteLine("SMS-----");
        Console.WriteLine($"Salary {salary} given to the {name}");
    }
}