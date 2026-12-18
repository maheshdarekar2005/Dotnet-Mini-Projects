//using System;
//using System.Collections.Generic;
//using System.Text;
///*
// * Q2. Create a class logicdemo  and write 3 static methods
//1.	Fact which  find factorial of a number 
//2.	Areaofsquare which will find area of a square 
//3.	IsOdd method which will print wether given number is odd or not.
// */

//namespace Assignment_Day_02
//{
//    class LogicDemo
//    {
//        public static int Fact(int num)
//        {
//            if (num == 0)
//            {
//                return 1;
//            }

//            return num * Fact(num - 1);
//        }
//        public static int AreaOfSquare(int num)
//        {
//            return num * num;
//        }
//        public static void IsOdd(int num)
//        {
//            if (num % 2 == 0)
//            {
//                Console.WriteLine($"{num} is Even");
//            }
//            else
//            {
//                Console.WriteLine($"{num} is Odd");
//            }
//        }
//    }
//    internal class Question2
//    {
//        private static void Main(String[] args)
//        {
//            Console.WriteLine(LogicDemo.Fact(5));
//            Console.WriteLine(LogicDemo.AreaOfSquare(20));
//            LogicDemo.IsOdd(43);
//        }
//    }
//}
