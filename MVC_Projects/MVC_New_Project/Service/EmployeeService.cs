public class EmployeeService : IEmpService
{
    private List<Employee>? employees;

    public EmployeeService()
    {
        employees = new List<Employee>()
        {
            new Employee(){Name = "Mahesh",Email="maheshdarekar2005@gmail.com",Department=Dept.IT},
            new Employee(){Name = "Tejas",Email="tejas@gmail.com",Department=Dept.HR},
            new Employee(){Name = "Shreyas",Email="shreyas@gmail.com",Department=Dept.Payroll}  
        };
    }
    public List<Employee>? GetAllEmployees()
    {
        return employees;
    }

    public Employee? GetById(int id)
    {
        var id1 = employees?.SingleOrDefault(x => x.Id==id);
        return id1;
    }
}