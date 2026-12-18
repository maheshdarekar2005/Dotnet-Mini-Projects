public delegate void MyDelagete(string name,double salary);
abstract public class Employee
{
    public event MyDelagete GiveSalary;
    private readonly int id;
    private static int getId;
    private string? name;
    protected double salary;
    private double netsalary;
    private const double tds = 0.1;
    protected const double maxSalary = 150000;
    public Employee(string name,double salary)
    {
        if (salary > maxSalary)
        {
            throw new Exception("Salary cant be more than maxsalary");
        }
        id = ++getId;
        Name = name;
        Salary=salary;
    }
    static Employee()
    {
        Console.WriteLine("State Bank Of India");
    }
    public int Id
    {
        get
        {
            return id;
        }
    }
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name=value;
        }
    }
    public double Salary
    {
        get
        {
            return salary;
        }
        protected set
        {
            salary=value;
        }
    }
    public double NetSalary
    {
        get
        {
            return netsalary;
        }
        protected set
        {
            netsalary=value;
        }
    }
    void giveNotification(string name,double salary)
    {
        GiveSalary(name,salary);
    }
    void basicSalary()
    {
        NetSalary = Salary- Salary *tds;
    }
    
    public void paySalary()
    {
        basicSalary();
        givebonus();
        giveNotification(Name,NetSalary);
    }
    public abstract void givebonus();
}