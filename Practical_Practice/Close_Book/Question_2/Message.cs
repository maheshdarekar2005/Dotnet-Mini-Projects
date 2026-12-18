public class Message
{
    public void SMS(double amt,double balance)
    {
        Console.WriteLine("SMS Generated...");
        Console.WriteLine($"The bonus is {amt} and the balance is {balance}");
        Console.WriteLine("-------------------------------------------------------------------------------------");
    }
    public void Email(double amt,double balance)
    {
        Console.WriteLine("Email Generated...");
        Console.WriteLine($"The bonus is {amt} and the balance is {balance}");
        Console.WriteLine("-------------------------------------------------------------------------------------");
    }
}