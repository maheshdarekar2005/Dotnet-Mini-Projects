public interface IEmpService
{
    public Employee? GetById(int id);
    public List<Employee>? GetAllEmployees();
}