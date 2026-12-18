using System;

class Employee
{
    int id;
    string firstname;
    double salary;
    double netsalary;
    string lastname;
    string middlename;
    static readonly double tds = 0.1;
    static int count = 0;
    const int maxcapacity = 3;
    static Employee()
    {
        Console.WriteLine("CDAC Mumbai SM VITA");
    }
    public Employee(string firstname,string lastname,double salary):this(firstname,"",lastname,salary)
    {
        
    }
    public Employee(string firstname,string middlename,string lastname,double salary)
    {
        if (count < maxcapacity && firstname.Length >= 3 && salary >= 10000)
        {   
            this.id = ++count;
            this.firstname=firstname;
            this.middlename=middlename;
            this.lastname=lastname;
            this.salary=salary;
        }
        else
        {
            throw new Exception("Cannot Create Object as it doesnt fulfill requirement");
        }
    }
    public void calculateSalary()
    {
        this.netsalary = this.salary - this.salary*tds;
    }
    public void display()
    {
        Console.WriteLine($"ID: {id}, Firstname: {firstname}, Lastname: {lastname}, NetSalary: {netsalary}");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine($"Original Salary is : {salary}");
    }
    public void giveBonus()
    {
        Console.WriteLine($"5% Bonus has been given to the {firstname} {lastname}");
        this.salary = this.salary + this.salary*0.05;
        calculateSalary();
    }
}