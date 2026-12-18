using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_02_Struct
{
    // struct Point
    // {
    //     public int x;
    //     public int y;
    //     public Point(int x, int y)
    //     {
    //         this.x = x;
    //         this.y = y;
    //     }
    //     internal void display()
    //     {
    //         Console.WriteLine($"X is = {x} and Y is = {y}");
    //     }
    // }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Console.WriteLine("Hello World");
            // Point p = new Point(10, 20);
            // p.display();
            // Point p1 = new Point();
            // p1.display();
            // p1 = p;
            // p1.display();
            string x,y;
            float a,b;
            Console.WriteLine("Enter two numbers: ");
            x = Console.ReadLine();
            y = Console.ReadLine();

            bool a1 = float.TryParse(x, out a);
            bool a2 = float.TryParse(y, out b);

            if(a1 && a2)
            {
                Console.WriteLine(a+b);
            }
        }
    }
}
