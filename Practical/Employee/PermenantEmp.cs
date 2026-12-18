public class PermanentEmp : Employee
{
    public PermanentEmp(string name,double salary) : base(name, salary)
    {
        
    }
    static double bonus = 0.1;
    public override void givebonus()
    {
        double sal = NetSalary+Salary*bonus;
        if(sal > maxSalary)
        {
            throw new Exception("Salary cant be more than maxSSalary");
        }
        NetSalary = sal;
    }
}