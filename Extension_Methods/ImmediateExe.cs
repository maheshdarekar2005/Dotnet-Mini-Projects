// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Program
// {
//     static void ImmediateEXE()
//     {
//         int[] numbers = {12,45,34,3,4,5,6,7,54,6,756,34,67,3,23};

//         int[] subIntArr = (from i in numbers where i < 10 select i).ToArray<int>();

//         var streams = numbers
//                       .Where(num => num < 10)
//                       .Select(num => num)
//                       .ToArray<int>();

//         Console.WriteLine("Using SQL");
//         foreach(var i in subIntArr)
//         {
//             Console.WriteLine(i);
//         }

//         Console.WriteLine("Using Streams");
//         foreach(var i in streams){
//             Console.WriteLine(i);
//         }

//         List<int> myList = (from i in numbers where i > 10 select i).ToList<int>();

//         var streamsList = numbers
//                           .Where(num => num > 10)
//                           .OrderBy(num => num)
//                           .Select(num => num)
//                           .ToList<int>();

//         Console.WriteLine("Using SQL");
//         foreach(var i in myList)
//         {
//             Console.WriteLine(i);
//         }
//         Console.WriteLine("Using Streams");
//         foreach(var i in streamsList)
//         {
//             Console.WriteLine(i);
//         }
//     }
//     static void Main(String[] args)
//     {
//         ImmediateEXE();
//     }
// }