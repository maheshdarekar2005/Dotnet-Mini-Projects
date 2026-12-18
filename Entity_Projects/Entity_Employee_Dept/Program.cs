internal class Program
{
    private static void Main(string[] args)
    {
        EmployeeService service = new EmployeeService();
        Employee e1 = new Employee()
        {
            Name = "Mahesh Darekar",
            Salary = 43798,
            DepartmentId = 1  
        };
        // service.InsertEmp(e1);
        // var get = service.GetById(e1);
        // service.InsertEmp(new Employee()
        // {
        //     Name = "Tejas Paigude",
        //     Salary = 9000,
        //     DepartmentId = 1
        // });
        // var ab = service.GetAllEmp();
        // if (ab != null)
        // {
        //     foreach (var i in ab)
        //     {
        //         Console.WriteLine(i);
        //     }
        // }
        // var getId = service.GetById(2);
        // Console.WriteLine(getId);
        // var getName = service.GetByName("Mahesh Darekar");
        // if (getName != null)
        // {
        //     foreach (var i in getName)
        //     {
        //         Console.WriteLine(i);
        //     }
        // }
        service.UpdateEmp(2, e1);
        var ab1 = service.GetAllEmp();
        if (ab1 != null)
        {
            foreach (var i in ab1)
            {
                Console.WriteLine(i);
            }
        }
        // service.DeleteById(4);
    }
}