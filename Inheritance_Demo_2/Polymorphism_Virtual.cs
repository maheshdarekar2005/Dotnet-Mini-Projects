/*
    Create class Employee wit member
    Id, name , salary, netsalary
    Create getter setter for salary 
    Create getter for Id

    Create 2 child class
    1 permanent emp and 
    2. contract emp

    In parent class declare  virtual method calaculate_netsal
    Let child class override calaculate_netsal()deduct salary-10% TDS in case of contract employee
    In case of permanent emp override calaculate_netsal()deduct salary-10% TDS and give HRA 20%
    Create array of employee class and store 5 object of both child.
    Write toString method to diplay sate of an object.
*/

using System;

class Employee
{
    int id;
    static int getId = 0;
    String name = "";
    double salary;
    // double netSalary;
    public const double tds = 0.1;
    public const double hra = 0.2;
    public Employee(String name, double salary)
    {
        Name = name;
        Salary = salary;
        this.id = ++getId;
    }
    public double Salary
    {
        get
        {
            return salary;
        }
        protected set
        {
            salary = value;
        }
    }
    double netSalary;

    public double NetSalary
    {
        get
        {
            return netSalary;
        }
        protected set
        {
            netSalary = value;
        }
    }
    public int ID
    {
        get
        {
            return id;
        }
    }
    public String Name
    {
        get
        {
            return name;
        }
        protected set
        {
            name = value;
        }
    }
    public virtual void calaculate_netsal()
    {
        NetSalary = Salary;
    }
    public override string ToString()
    {
        return $"ID:{ID}\t Name:{Name}\t NetSalary:{NetSalary}";
    }
}
class ContractEmp : Employee
{
    public ContractEmp(String name, double salary) : base(name, salary)
    {

    }
    public override void calaculate_netsal()
    {
        NetSalary = Salary - Salary * tds;
    }
}
class PermanentEmp : Employee
{
    public PermanentEmp(String name, double salary) : base(name, salary)
    {

    }
    public override void calaculate_netsal()
    {
        NetSalary = Salary - Salary * tds + Salary *hra;
    }
}
class Program
{
    private static void Main(String[] args)
    {
        Employee[] emp = new Employee[5];
        emp[0] = new PermanentEmp("Mahesh Darekar", 1000);
        emp[1] = new ContractEmp("Tejas Paigude", 500);
        emp[2] = new PermanentEmp("Shreyas Patil", 2000);
        emp[3] = new ContractEmp("Ritesh Chidrawar", 300);
        emp[4] = new PermanentEmp("Nishita Sable", 1500);

        foreach (Employee i in emp)
        {
            i.calaculate_netsal();
            Console.WriteLine(i.ToString());
        }
    }
}