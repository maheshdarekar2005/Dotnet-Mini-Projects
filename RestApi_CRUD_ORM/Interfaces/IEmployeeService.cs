public interface IEmployeeService
{
    Employee? GetEmployee(int id);
    IEnumerable<Employee>getAllEmployee();
    Employee? Add(Employee employee);
    Employee? Delete(int id);
    Employee? Update(int id,Employee employee);
    IEnumerable<Department>getAllDepartment();
}