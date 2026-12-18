using System;

class Abc
{
    public Abc(string? name)
    {
        Name=name;
        Console.WriteLine(Name);
    }
    public string? Name
    {
        get;
        set;
    }
}
class main
{
    static void Main()
    {
        Abc a1 = new Abc("Mahesh");
        a1.Name="Shreyas";
        Console.WriteLine(a1.Name);
    }
}