//using System;
//using System.Collections.Generic;
//using System.Text;

///*
// * Q3. Solve above program again but this time declare class as static.[utility class]
// */
//namespace Assignment_Day_02
//{
//    static class LogicDemo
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
//    internal class Question3
//    {
//        private static void Main(String[] args)
//        {
//            Console.WriteLine(LogicDemo.Fact(5));
//            Console.WriteLine(LogicDemo.AreaOfSquare(20));
//            LogicDemo.IsOdd(43);
//        }
//    }
//}
