
public class EmployeeService : IEmpService
{
          private static List<Employee>? _employeeList;

        public EmployeeService()
        {
         _employeeList = new List<Employee>(){
        new Employee {  Name = "Mary", Department = Dept.HR, Email = "mary@CDACtech.com" },
        new Employee {  Name = "John", Department = Dept.IT, Email = "john@CDACtech.com" },
        new Employee {  Name = "Sam", Department = Dept.IT, Email = "sam@CDACtech.com" },
              };
        } 
    public Employee Add(Employee employee)
    {
        _employeeList.Add(employee);

   
        return employee;
    }

    public Employee? Delete(int Id)
    {
        var emp = _employeeList.SingleOrDefault(e => e.Id == Id);
        if (emp != null)
        {
            _employeeList.Remove(emp);
        }
        return emp;
    }

    public IEnumerable<Employee>? GetAllEmployee()
    {
        return _employeeList;
    }

    public Employee? GetEmployee(int Id)
    {
        return  _employeeList.SingleOrDefault(e => e.Id == Id);
    
    }

    public IEnumerable<Employee>? GetEmployee(string name)
    {
        return _employeeList?.FindAll((e)=>e.Name==name);
    }
}