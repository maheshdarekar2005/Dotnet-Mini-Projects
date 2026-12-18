public class EmployeeService : IEmployeeService
{
    public static List<Employee> employeesList;
    public EmployeeService()
    {
        employeesList = new List<Employee>()
        {
            new Employee{Name = "Mahesh",Email="abc@gmail.com",Salary=10000},
            new Employee{Name = "Ritesh",Email="xyz@gmail.com",Salary=20000},
            new Employee{Name = "Shreyas",Email="pqr@gmail.com",Salary=30000}  
        };
    }

    public Employee Create(Employee employee)
    {
        employeesList.Add(employee);
        return employee;
    }

    public Employee Delete(int id)
    {
        var obj = employeesList.SingleOrDefault(x=>x.Id==id);
        if (obj != null)
        {
            employeesList.Remove(obj);
            return obj;
        }
        return null;
    }

    public List<Employee> GetAllEmployees()
    {
        return employeesList;
    }

    public Employee GetById(int id)
    {
        var obj = employeesList.SingleOrDefault(x=>x.Id==id);
        if (obj != null)
        {
            return obj;
        }
        return null;
    }

    public Employee Update(int id, Employee employee)
    {
        var obj = employeesList.SingleOrDefault(x=>x.Id==id);
        if(obj != null)
        {
            obj.Email=employee.Email;
            obj.Name=employee.Name;
            obj.Salary=employee.Salary;
            return obj;
        }
        return null;
    }
}