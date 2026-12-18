using System;
class Program
{
    private static void Main(string[] args)
    {
        Employee e1 = new Employee("Mahesh","Darekar",12000);
        Employee e2 = new Employee("Mahesh","Haribhau","Darekar",30000);
        Employee e3 = new Employee("Tejas","Paigude",20000);
        

        e1.calculateSalary();
        e1.display();

        e2.calculateSalary();
        e2.display();

        e3.calculateSalary();
        e3.display();

        try
        {
            Employee e4 = new Employee("Shreyas","Patil",50000);
            e4.calculateSalary();
            e4.display();
        }
        catch(Exception e)
        {
            Console.WriteLine(e);
        }
    }
}