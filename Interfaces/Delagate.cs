// /*
// declare a deagate int sqr(int)
// create a class calculator with two static method 
// 1. public static int mysquare(int no)
// 2. public int cube(int no)
// above method will return square and cube of a number 
// using delagate invoke this method
// */
// using System;

// class Calculator
// {
//     delegate int cal(int no);  // declared the delegate
//     public static int mysquare(int no)
//     {
//         return no*no;
//     }
//     public int cube(int no){
//         return no*no*no;
//     }
//     public static void Main(String[] args)
//     {
//         Calculator c = new Calculator();
//         // cal c1 = mysquare;
//         // cal c2 = c.cube;
//         // Console.WriteLine(c1(2));
//         // Console.WriteLine(c2(2));

//         cal c3 = mysquare;
//         c3 += c.cube;   // this is multicase delegate
//         Console.WriteLine(c3(2));  // here 8 overrides the 4 which is of mysquare o/p
//     }
// }