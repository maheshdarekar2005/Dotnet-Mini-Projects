namespace Enum
{
    enum EmpType  // A custom enumeration.
    {
        Manager,       // = 0
        Grunt,         // = 1
        Contractor,    // = 2
        VicePresident  // = 3
    }

    class Program
    {
        static void Main(string[] args)
        {
            EmpType emp = EmpType.Contractor;
            AskForBonus(emp);

            // Prints out "emp is a Contractor".
            Console.WriteLine("emp is a {0}.", emp.ToString());//
            Console.WriteLine("emp is a {0}.", emp.GetType().BaseType);  // Prints out "emp is a System.Enum".
            Console.WriteLine("emp is a {0}.", emp.GetType().BaseType.BaseType);  // Prints out "emp is a System.ValueType".
            Console.WriteLine("emp is a {0}.", emp.GetType().BaseType.BaseType.BaseType);  // Prints out "emp is a System.Object".  
                                                                                           // Prints out "Contractor = 2".
            Console.WriteLine("{0} = {1}", emp.ToString(), (int)emp);



        }
        static void AskForBonus(EmpType e)
        {
            switch (e)
            {
                case EmpType.Manager:
                    Console.WriteLine("How about stock options instead?");
                    break;
                case EmpType.Grunt:
                    Console.WriteLine("You have got to be kidding...");
                    break;
                case EmpType.Contractor:
                    Console.WriteLine("You already get enough cash...");
                    break;
                case EmpType.VicePresident:
                    Console.WriteLine("VERY GOOD, Sir!");
                    break;
            }
        }



    }
}
