using System;

class Program
{
    static void Main(String[] args)
    {
        Car c = new Car("Nano OG",10);
        Console.WriteLine(GC.GetTotalMemory(false));
        Console.WriteLine(GC.MaxGeneration + 1);   // will give 3 because generation are = 0,1,2
        Console.WriteLine("Generation of Object : "+ GC.GetGeneration(c));    // newely created object will be in by default Gen 0
        GC.WaitForPendingFinalizers();             // Good Practice to call
        GC.Collect(0,GCCollectionMode.Forced);
        Console.WriteLine(GC.GetTotalMemory(false));
    }
}