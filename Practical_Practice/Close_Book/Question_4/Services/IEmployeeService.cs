public interface IEmployeeService
{
    List<Employee>GetAllEmployees();
    Employee GetById(int id);
    Employee Delete(int id);
    Employee Update(int id,Employee employee);
    Employee Create(Employee employee);
}