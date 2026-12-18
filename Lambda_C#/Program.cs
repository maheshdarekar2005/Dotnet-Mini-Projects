// delegate int Factorial(int num);
// internal class Program
// {
//     private static void Main(string[] args)
//     {
//         Factorial fact = num =>
//         {
//             int factorial = 1;
//             if(num <= 1)
//             {
//                 return 1;
//             }
//             for(int i = 2; i <= num; i++)
//             {
//                 factorial *= i;
//             }
//             return factorial;
//         };
//         Console.WriteLine("Factorial of 5 : " + fact(5));
//     }
// }