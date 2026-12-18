public class Employee
{
    public static int getId;
    int id;
    public Employee()
    {
        id = ++getId;
    }
    public int Id
    {
        get{return id;}
    }
    public String? Name{get;set;}
    public String? Email{get;set;}
    public Dept? Department { get; set; }


    public override string ToString()
        {
            return String.Format("{0} {1} {2} {3}", Id, Name, Email, Department);
        }
}
 public enum Dept
    {
        HR,
        Payroll,
        IT
    }
