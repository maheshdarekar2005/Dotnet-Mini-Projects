using System;
delegate int Factorial(int num);
class Program
{
    private static void Main(String[] args)
    {
        Factorial fact = delegate(int num)
        {
            int fact = 1;
            if(num <= 1){
                return 1;
            }
            for(int i = 2; i <= num; i++)
            {
                fact *= i;
            }
            return fact;
        };
        //int result = fact(5);
        Console.WriteLine($"Factorial of 5 is : {fact(5)}");
    }
}