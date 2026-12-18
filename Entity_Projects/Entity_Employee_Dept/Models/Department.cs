using System.ComponentModel.DataAnnotations;

public class Department
{
    [Key]
    public int DepartmentId{get;set;}
    public String? DeptName{get;set;}
    public ICollection<Employee?>?Employees{get;set;}
    public override string ToString()
    {
        return $"DeptId: {DepartmentId}\t DeptName: {DeptName}";
    }
}