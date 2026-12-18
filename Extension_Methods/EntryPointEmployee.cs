class Entry
{
    private static void Main(string[] args)
    {
        EmployeeService service = new EmployeeService();

        Employee e1 = new Employee
        {
            Name = "Raj",
            Gender = "Male",
            Salary = 50000
        };

        Employee e2 = new Employee
        {
            Name = "Mona",
            Gender = "Female",
            Salary = 68900
        };

        Employee e3 = new Employee
        {
            Name = "Raj",
            Gender = "Male",
            Salary = 69800
        };

        service.Add(e1);
        service.Add(e2);
        service.Add(e3);

        // Display all employees
        display(service);   

        // Display employees by name
        displaybyname(service, "Raj");

        // Display employee by ID
        displaybyID(service, 2);

        // Remove employee
        service.remove(2);

        // Update employee name
        service.update(3, "Margarita");

        // Display after update and removal
        display(service);
    }

    static void display(EmployeeService service)
    {
        var datalist = service.display();

        foreach (var d in datalist)
        {
            Console.WriteLine(
                $"{d.ID} {d.Name} {d.Gender} {d.Salary}");
        }
    }

    static void displaybyname(EmployeeService service, string? name)
    {
        List<Employee> list = service.Getemp(name!);

        foreach (var d in list)
        {
            Console.WriteLine(
                $"{d.ID} {d.Name} {d.Gender} {d.Salary}");
        }
    }

    static void displaybyID(EmployeeService service, int ID)
    {
        Employee? d = service.Getemp(ID);

        if (d != null)
        {
            Console.WriteLine(
                $"{d.ID} {d.Name} {d.Gender} {d.Salary}");
        }
        else
        {
            Console.WriteLine("Employee not found!");
        }
    }
}

/*
Disply all product name and in stock whose product number is greater than or equal to 7000 (not possible with direct keyword)

Display all words group by first letter where first letter = 'c'
*/