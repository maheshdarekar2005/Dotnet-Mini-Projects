// using System;
// using System.Collections.Generic;
// using System.Text;
// /*
//  * Q7. Create class Employee with member variable Id, name, salary. 
//  * Write parameterized constructor and initialized instance member. 
//  * Create static constructor which will print name of company. 
//  * Write To string method to display Id and Salary. Create 2 object and print it’s state.
//  */

// namespace Assignment_Day_02
// {
//     class Employee
//     {
//         int id;
//         string name;
//         double salary;
//         static Employee()
//         {
//             Console.WriteLine("Google India");
//         }
//         public Employee(int id,string name,double salary)
//         {
//             this.id=id;
//             this.name=name;
//             this.salary=salary;
//         }
//         public override string ToString()
//         {
//             return $"Id: {id}\t Name: {name}\t Salary: {salary}";
//         }
//     }   
//     internal class Question7
//     {
//         private static void Main(string[] args)
//         {
//             Employee e1 = new Employee(1,"Mahesh",10000);
//             Console.WriteLine(e1.ToString());
//             Employee e2 = new Employee(2,"Tejas",20000);
//             Console.WriteLine(e2.ToString());
//         }
//     }
// }
