public class Employee
{
    public int Id{get;set;}
    static int getId;
    public Employee()
    {
        Id = ++getId;
    }
    public String? Name{get;set;}
    public String? Email{get;set;}
    public double Salary{get;set;}
}