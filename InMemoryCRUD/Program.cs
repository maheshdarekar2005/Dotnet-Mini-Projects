internal class Program
{
    private static void Main(string[] args)
    {
        EmployeeService e1 = new EmployeeService();
        Employee emp1 = new Employee { Name = "Mahesh", Email = "maheshdarekar2005@gmail.com", Department = Dept.IT };
        var list_All = e1.GetAllEmployee();
        foreach (var i in list_All)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine(e1.Add(emp1));
        var a = e1.Delete(4);
        var b = e1.GetEmployee(2);
        IEnumerable<Employee?> c = e1.GetEmployee("Sam");

        Console.WriteLine(a);
        Console.WriteLine(b);
        foreach (var i in c)
        {
            Console.WriteLine(i);
        }
    }
}