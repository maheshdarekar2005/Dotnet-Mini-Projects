// class Employee
// {
//     double salary;
//     int empno;
//     // getter and setter
//     public int ID
//     {
//         get
//         {
//             return empno;
//         }
//     }
//     public double Salary
//     {
//         get
//         {
//             return salary;
//         }
//         set
//         {
//             if(value > 500 && value < 2000)
//             {
//                 salary=value;
//             }
//             else
//             {
//                 throw new Exception("Cant Assign the value");
//             }
//         }
//     }
// }
// internal class Program
// {
//     private static void Main(string[] args)
//     {
//         Employee emp = new Employee();
//         emp.Salary=1000;
//         double w1 = emp.Salary;
//         // Console.WriteLine(emp.Salary);
//         Console.WriteLine(emp.ID);
//         Console.WriteLine("Salary is = " + w1);
//     }
// }