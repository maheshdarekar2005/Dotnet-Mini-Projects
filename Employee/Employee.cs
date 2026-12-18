/*
create a class employee having instance members id, name and salary and having para const create two ob with valu 1, raj, 50000, 2, kavita, 80000. using display method print id name salary. print e1.equals(e2) and e1 == e2.
*/
class Employee
{
    int id;
    string name;
    double salary;
    public Employee()
    {
        id = 0;
        name = "";
        salary = 0.0;
    }
    public Employee(int id,string name, double salary)
    {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }
    public void display()
    {
        Console.WriteLine($"Id is = {id} Name is = {name} Salary is = {salary.ToString("F1")}");
    }
}