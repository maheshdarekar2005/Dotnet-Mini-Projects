// internal class Program 
// {
//     public int sum(int a,int b)
//     {
//         return a+b;
//     }
//     private static void Main(string[] args)
//     {
//         Console.WriteLine("Hello, World!");
//         Console.WriteLine("Hello " +5 + " Hello " + 10);
//         Program p1 = new Program();
//         int ans = p1.sum(12,32);
//         Console.WriteLine("Ans is ={0}{1}{2}", ans , 12, " HEllo");
//         Console.WriteLine($"Ans is = {ans} String is = {"HELLO"}");
//     }
// }
/*
    top level class are either internal or public
    by default member of class are private
    CLR will call the main method

    Complete Flow =
    -> OS will call _corexemain(it is native code)
    -> _corexe will call CLR
    -> CLR will call main
    -> main will give .dll
    -> dll contains MSIL and metadata
    -> CLR will call JIT
    -> JIT convert MSIL to Native Code

    Placeholder is like the order in which output should display
    If you will not give them , then you will not get any error

    if there is not any main method in program then it will give -CorDllMain

    **ILDASM  == Intermediate Language Disassembler (used to view the MSIL code)
*/