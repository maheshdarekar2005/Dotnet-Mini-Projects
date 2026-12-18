public class TempEmp : Employee
{
    const double bonus = 1000;
    public TempEmp(String? name,double salary) : base(name, salary)
    {
        
    }
    public override double giveBonus()
    {
        NetSalary = Salary+bonus;
        giveNotification(bonus,NetSalary);
        return bonus;
    }
}