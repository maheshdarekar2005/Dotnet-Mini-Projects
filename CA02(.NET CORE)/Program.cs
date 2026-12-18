/*
 * Create a class calculator having two methods square and cube which will return square anfd cube of a number respectively
 */
namespace CA02_.NET_CORE_
{
    internal class Calculator
    {
    public int square(int a)
    {
        return a * a;
    }
    public int cube(int a)
    {
        return a * a * a;
    }
    
        static void Main(string[] args)
        {
            Calculator cal = new Calculator();
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Cube of Number is = " + cal.cube(2));
            Console.WriteLine("Square of Number is = " + cal.square(2));
        }
        ~Calculator()
        {
            Console.WriteLine("Desctrucctor is called");
        }
    }
}
