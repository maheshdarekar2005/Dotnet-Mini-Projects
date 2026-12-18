public class Department
{
    public int DepartmentId{get;set;}
    public String? DepartmentName{get;set;}
    public ICollection<Employee>?Employees{get;set;}
}