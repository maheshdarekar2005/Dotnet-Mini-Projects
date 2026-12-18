using System.Text.Json.Serialization;

public class Employee
{
    public int EmployeeId{get;set;}
    public String? Name{get;set;}
    public String? Email{get;set;}
    public int? DepartmentId { get; set; }
    [JsonIgnore]
    public Department? Department{get;set;}
}