internal class EmployeeService : IEmpService
{
    public static List<Employee>? _employeeList;
    public EmployeeService()
    {
        _employeeList = new List<Employee>()
        {
            new Employee {  Name = "Mary", Department = Dept.HR, Email = "mary@CDACtech.com" },
            new Employee {  Name = "John", Department = Dept.IT, Email = "john@CDACtech.com" },
            new Employee {  Name = "Sam", Department = Dept.IT, Email = "sam@CDACtech.com" },
        };
    }
    public Employee? Add(Employee employee)
    {
        _employeeList.Add(employee);
        return employee;
    }

    public Employee? Delete(int Id)
    {
        var employee = _employeeList.SingleOrDefault(x => x.Id == Id);
        if (employee != null)
        {
            _employeeList.Remove(employee);
        }
        return employee;
    }

    public IEnumerable<Employee?> GetAllEmployee()
    {
        return _employeeList;
    }

    public Employee? GetEmployee(int Id)
    {
        Employee employee = _employeeList.FirstOrDefault(x => x.Id == Id);
        return employee;
    }

    public IEnumerable<Employee?> GetEmployee(string name)
    {
        var employee = _employeeList.Where(x => x.Name == name);
        return employee;
    }
}