public class Department
{
    public int DepartmentId{get;set;}
    public String? Name{get;set;}
    public ICollection<Employee>Employees{get;set;}
}