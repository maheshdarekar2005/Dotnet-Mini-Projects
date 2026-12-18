    using MVCDI.Models;
 public interface IEmpService
 {

     Employee? GetEmployee(int Id);
     IEnumerable<Employee> GetEmployee(string name);
     IEnumerable<Employee>? GetAllEmployee();
     Employee Add(Employee employee);
     Employee? Delete(int Id);
 }