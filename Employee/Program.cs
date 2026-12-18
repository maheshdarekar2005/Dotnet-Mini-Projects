internal class Program
{
    private static void Main(string[] args)
    {
        Employee e1 = new Employee(1,"Raj",50000);
        Employee e2 = new Employee(2, "Kavita",80000);
        Employee e3 = new Employee();
        e1.display();
        e2.display();
        e3.display();
        Console.WriteLine("Hello, World!");
        Console.WriteLine(e1);
        Console.WriteLine(e1.ToString());
        int @int = 10;
        Console.WriteLine(@int);  // it will print 10
    }
}
/*// create a class employee having instance members id, name and salary and having para const create two ob with valu 1, raj, 50000, 2, kavita, 80000. using display method print id name salary. print e1.equals(e2) and e1 == e2.*/