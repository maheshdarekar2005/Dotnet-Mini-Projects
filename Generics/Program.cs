// /*
// write a program using delegate
// write a method which will return true if number is even else false
// write a method which will return factorial of a number
// write a method which will print square of a number
// */
// using System;

// class Program
// {
//     public delegate T mydelegate<T>(T a);
//     public static bool even_Odd(int num)
//     {
//         return num%2==0;
//     }
//     public static int squareNum(int num)
//     {
//         Console.WriteLine(num*num);
//     } 
//     public static int fact(int num)
//     {
//         if(num == 0)
//         {
//             return 1;
//         }
//         return fact*fact(num-1);
//     }
//     static void Main(String[] args)
//     {
//         mydelegate<int> = squareNum(10);
//         mydelegate<int> = fact(5);
//         mydelegate<int> = even_Odd(3);
//     }
// }

using System;

class Program
{
    static bool evenodd(int num)
    {
        return num%2==0;
    }
    static int fact(int num)
    {
        if(num ==0)
        {
            return 1;
        }
        return num * fact(num-1);
    }
    static void square(int num)
    {
        Console.WriteLine(num*num);
    }
    static void Main(String[] args)
    {
        int a = 4;
        Predicate<int> isEven = evenodd;
        bool isevenodd = isEven(a);
        Console.WriteLine(isevenodd);

        Func<int,int> Fact = fact;
        int ab = Fact(a);
        Console.WriteLine(ab);

        Action<int> sqr = square;
        sqr(a);
    }
}