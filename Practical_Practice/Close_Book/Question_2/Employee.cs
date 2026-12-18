public delegate void Mydelegate(double amt,double salary);
abstract public class Employee
{
    public event Mydelegate? mydelegate1;
    readonly int id;
    String? name;
    double salary;
    double netSalary;
    static int getId;
    public static double tds = 0.1;
    static Employee()
    {
        Console.WriteLine("Name of the Company: Capgemini_HR_DEPT");
    }
    public Employee(String? name,double salary)
    {
        id = ++getId;
        Name = name;
        Salary = salary;
    }
    public int Id
    {
        get{return id;}
    }
    public String? Name
    {
        get
        {
            return name;
        }
        protected set
        {
            if(name?.Length < 2 || name?.Length > 15)
            {
                throw new Exception("Name cannot have more than 15 characters or less than 2 characters");
            }
            name = value;
        }
    }
    public double Salary
    {
        get{return salary;}
        protected set
        {
            salary = value;
        }
    }
    public double NetSalary
    {
        get{return netSalary;}
        protected set
        {
            netSalary= value;
        }
    }
    public double calculateSalary()
    {
        double taxAmount = Salary*tds;
        NetSalary = Salary-taxAmount;
        return taxAmount;
    }
    public abstract double giveBonus();
    public void giveNotification(double amt,double salary)
    {
        mydelegate1(amt,salary);
    }
}