using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary_Math_Demo;

namespace EntryPointMathDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyMath math = new MyMath();
            int add = math.add(10, 20);
            Console.WriteLine($"Addition of two numbers is : {add}");
        }
    }
}
