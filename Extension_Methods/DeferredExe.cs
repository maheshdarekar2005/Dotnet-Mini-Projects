// using System;
// using System.Linq;

// class Program
// {
//     public static void QueryForEvenNo()
//     {
//         int[] numbers = {12,43,54,76,54,67,54,7,45,67,8};

//         // one way
//         var evenNo = from num in numbers where num % 2 == 0 orderby num select num;

//         foreach(var i in evenNo)
//         {
//             Console.WriteLine(i);
//         }

//         // second way 
//         var evenNo2 = numbers
//                       .Where(num => num%2==0)
//                       .OrderBy(num => num)
//                       .Select(num => num);
        
//         foreach(var i in evenNo2)
//         {
//             Console.WriteLine(i);
//         }
//     }
//     static void Main(String[] args)
//     {
//         QueryForEvenNo();
//     }
// }