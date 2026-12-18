// using System;

// namespace inheritance
// {
//     class A
//     {
//         public int i = 10;
//         public void show()
//         {
//             Console.WriteLine("Hello Parent");
//         }
//     }
//     class B : A
//     {
//         new int i;
//         new public void show()    // here new keyword is used to remove the warning of the method hiding
//         {
//             base.show();
//             Console.WriteLine("Hello Child");
//         }
//     }
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             B b = new B();
//             b.show();
//         }
//     }
// }