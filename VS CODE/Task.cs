class Program
{
    static void Main(String[] args)
    {
        Thread.CurrentThread.Name = "Main";
        Task taskA = new Task(() => Console.WriteLine("Hello Main"));
        taskA.Start();

        Console.WriteLine("Hello form {0}",Thread.CurrentThread.Name);
        taskA.Wait();
        Console.WriteLine("Done");
    }
}