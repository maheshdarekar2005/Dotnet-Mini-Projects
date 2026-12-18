public class TempEmp : Employee
{
    public TempEmp(string name,double salary):base(name,salary)
    {
        
    }
    static  double bonus = 0.05;
    // double sal = NetSalary+Salary*bonus;
    public override void givebonus()
    {
        double sal = NetSalary + Salary*bonus;
        if (sal > maxSalary)
        {
            throw new Exception("Salary cant be more than maxsalary");
        }
        NetSalary = sal;
    }
}