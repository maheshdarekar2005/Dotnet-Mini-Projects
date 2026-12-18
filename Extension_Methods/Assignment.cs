// /*
// int[] a={5,8,9,2,1};
// Q1. display all number<=5
// Q2. display all even number
// numbers.Where((r) => r %2==0).Select((data) => data);

// from g in number where g%2==0  select g;

// Q3. display all odd number
// Q4 display all number>=8
// String[] str={“hello”,”hi”,”go”,”bye”}
// Q1. display all string starting with letter h
// */
// using System;
// using System.Linq;

// class Program
// {
//     private static void Main(String[] args)
//     {
//         int[] a={5,8,9,2,1};
//         // Question 1 = 
//         Console.WriteLine("Question 1");
//         Console.WriteLine("First Way = ");
//         var numberlessthan5 = a.Where(a => a < 5).Select(a=>a);
//         foreach(var i in numberlessthan5)
//         {
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("Second Way = ");
//         var numberlessthan5_ = from i in a where i < 5 select i;
//         foreach(var i in numberlessthan5_)
//         {
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("==============================================================================================");

//         // Question 2 =
//         Console.WriteLine("Question 2 = ");
//         Console.WriteLine("First Way = ");
//         var allEvenNumbers = a.Where(num => num % 2 == 0).Select(num => num);
//         foreach(var i in allEvenNumbers){
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("Second Way = ");
//         var allEvenNumbers_ = from i in a where i%2==0 select i;
//         foreach(var i in allEvenNumbers_){
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("==============================================================================================");

//         // Question 3 =
//         Console.WriteLine("Question 3 = ");
//         Console.WriteLine("First Way = ");
//         var allOddNumbers = a.Where(num => num%2 != 0).Select(num => num);
//         foreach(var i in allOddNumbers){
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("Second Way = ");
//         var allOddNumbers_ = from i in a where i % 2 != 0 select i;
//         foreach(var i in allOddNumbers_){
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("==============================================================================================");

//         // Question 4 =
//         Console.WriteLine("Question 4 = ");
//         Console.WriteLine("First Way = ");
//         var allNumbergreaterthan8 = a.Where((num) => num >= 8).Select(num => num);
//         foreach(var i in allNumbergreaterthan8){
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("Second Way = ");
//         var allNumbergreaterthan8_ = from i in a where i >= 8 select i;
//         foreach(var i in allNumbergreaterthan8_)
//         {
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("==============================================================================================");

//         /*
//             String[] str={“hello”,”hi”,”go”,”bye”}
//             Q1. display all string starting with letter h
//         */
//         Console.WriteLine("First Way = ");
//         String[] str = {"hello","hi","go","bye"};
//         var startingwithh = str.Where(x => x.StartsWith('h')).Select(x => x);
//         foreach(var i in startingwithh){
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("Second Way = ");
//         var startingwithh_ = from i in str where i.StartsWith('h') select i;
//         foreach(var i in startingwithh_)
//         {
//             Console.WriteLine(i + "\t");
//         }
//         Console.WriteLine("==============================================================================================");
//     }
// }