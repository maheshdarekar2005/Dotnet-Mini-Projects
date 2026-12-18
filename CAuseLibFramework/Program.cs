using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CL_Lib_Demo;

namespace CAuseLibFramework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyMathLibDemo math = new MyMathLibDemo();
            int square = math.sqr(10);
            Console.WriteLine(square);
        }
    }
}
