public class Message
{
    public void SMS(double amt,double balance)
    {
        Console.WriteLine("SMS Generated...");
        Console.WriteLine($"The {amt} is and the remaining balance is {balance}");
        Console.WriteLine("-----------------------------------------------------------------------------------------");
    }
    public void Email(double amt, double balance)
    {
        Console.WriteLine("Email Generated...");
        Console.WriteLine($"The{amt} is and the remaining balance is {balance}");
        Console.WriteLine("-----------------------------------------------------------------------------------------");
    }
}