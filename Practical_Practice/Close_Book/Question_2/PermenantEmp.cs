public class PermenantEmp:Employee
{
    const double bonus = 4999;
    const double incentive = 0.03;
    public PermenantEmp(String? name,double salary) : base(name, salary)
    {
        
    }
    public override double giveBonus()
    {
        // NetSalary = Salary+=Salary*incentive;
        double amountBonus = bonus + bonus*incentive;
        if(amountBonus > 5000)
        {
            throw new Exception("Bomus amount cannot be more than 5000");
        }
        NetSalary = amountBonus+Salary;
        giveNotification(amountBonus,NetSalary);
        return amountBonus;
    }
}