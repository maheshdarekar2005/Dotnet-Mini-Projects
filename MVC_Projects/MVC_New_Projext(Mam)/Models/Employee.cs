using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Employee
{
    public int Id{get;set;}
    [Required]
    [DisplayName("Employee Name")]
    public String? Name{get;set;}
    [Required]
    [DataType(DataType.EmailAddress)]
    public String? Email{get;set;}
    public int DepartmentId{get;set;}
    [JsonIgnore]
    public Department? Department{get;set;}
}