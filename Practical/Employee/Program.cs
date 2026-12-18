/*
    Create abstract class Employee having member id, name, salary, netsalary
    It has method givebasic_salary which will set netsalary after deduction 10%TDS
    it has abstract method givebonus
    Id should be autoincrement and should be readonly property
    Write getter setter for name and salary
    Salary can be set only by child class
    Create two child class permanentEmp and tempEmp
    permanentEmp get bonus of 10%[ declare this as static veriable ]
    const maxsalay=150000.
    Ensure that you are not paying more then 150000 to any employee
    Bonus for tempEmp is 5% sal
    When you load application it should print name of company
    When you give salary it should give SMS and Email to the employee.
    Crate Array of Employee and store all child class object.
*/
public class Program
{
    private static void Main(string[] args)
    {
        Employee[] arr = new Employee[3];
        Message m = new Message();
        arr[0] = new TempEmp("Mahesh",10000);
        arr[1] = new PermanentEmp("Tejas",30000);
        arr[2] = new PermanentEmp("Shreyas",40000);

        for(int i = 0; i < 3; i++)
        {
            arr[i].GiveSalary += m.Email;
            arr[i].GiveSalary += m.SMS;
        }

        foreach(var i in arr)
        {
            i.paySalary();
        }
        
    }
}