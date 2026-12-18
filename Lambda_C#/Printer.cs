// /*
// create a class printer having method print which has parameter of type delegate myPrinter
// create object of the class and call the method and pass matching lambda expression
// */
// using System;

// delegate void Printer1();
// class Printer
// {
//     // Printer1 print = () =>
//     // {
//     //     Console.WriteLine("I am Print Method");  
//     // }; 
//     public void print(Printer1 print)
//     {
//         print();
//     }
// }
// class Run
// {
//     private static void Main(String[] args)
//     {
//         Printer p = new Printer();
//         p.print(() =>
//         {
//             Console.WriteLine("I am Print Method of the Print class");  
//         });
//     }
// }
using System;

// delegate void Print(String name);
class Printer
{
    public void printname(Action<String> name)  // we used here predefined delegate
    {
        name("Mahesh");
    }
}
class Run
{
    private static void Main(String[] args)
    {
        Printer p = new Printer();
        p.printname((name) =>
        {
           Console.WriteLine("My Name is " + name); 
        });
    }
}