public interface IData_Base_Service
{
    public Employee? Get_By_Id(int id);
    public List<Employee>? Get_All_Employees();
    public Employee? AddEmployee(Employee employee);
    public Employee? Delete(int id);
    IEnumerable <Department?> GetAllDepartment();
    Employee Update(Employee employeeChanges);
}