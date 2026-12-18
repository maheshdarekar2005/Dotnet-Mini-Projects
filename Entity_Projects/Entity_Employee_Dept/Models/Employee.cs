using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Employee
{
    [Key]
    public int Id { get; set; }
    public String? Name { get; set; }
    public double? Salary { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public override string ToString()
    {
        return $"Id: {Id}\t Name {Name}\t Salary: {Salary}\t Department: {Department?.DeptName}";
    }
}