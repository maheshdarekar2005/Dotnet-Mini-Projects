// using System;
// namespace ConsoleApplication7
// {
//     class shape
//     {
//         public int H;
//         public int W;
//         public shape(int h, int w)
//         {
//             H = h;
//             W = w;
//         }
//         public virtual double area()
//         {
//             return 0;
//         }
//     }
//     class rectangle : shape
//     {
//         public rectangle(int p, int q) : base(p, q) { }
//         public override double area()
//         { return H * W; }
//     }
//     class triangle : shape
//     {
//         public triangle(int p, int q) : base(p, q) { }
//         public sealed override double area()
//         { return (H * W) / 2.0; }
//     }
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             shape s1 = new shape(10,20);
//             shape s2 = new triangle(10,20);
//             Console.WriteLine(s2.area());
//             shape s3 = new rectangle(20,30);
//             Console.WriteLine(s3.area());
//         }
//     }
    
// }