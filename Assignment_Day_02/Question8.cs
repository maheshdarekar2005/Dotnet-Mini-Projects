// using System;
// using System.Collections.Generic;
// using System.Text;

// /*
//  * Q8. . Create class Employee with private member Id, name, salary. 
//  * Write parameterized constructor in this constructor call setter method.
//  * Write getter setter for id, name and salary. Write validation for name, length of name can not be < then 3.
//  * You will be writing validation in setter method of name.
// Create 3 object and print Id, name and salary in entry point class by calling getter method.
// Update one employee name by calling setter method of name.

//  */
// namespace Assignment_Day_02
// {
//     class Employee
//     {
//         int id;
//         string name;
//         double salary;
//         public Employee(int id,string name,double salary)
//         {
//             setId(id);
//             setName(name);
//             setSalary(salary);
//         }
//         public void setId(int id)
//         {
//             this.id = id;
//         }
//         public void setName(string name)
//         {
//             if(name.Length < 3)
//             {
//                 throw new Exception("Name length cant be less than 3");
//             }
//             this.name = name;
//         }
//         public void setSalary(double salary)
//         {
//             this.salary = salary;
//         }
//         public int getId()
//         {
//             return id;
//         }
//         public string getName()
//         {
//             return name;
//         }
//         public double getSalary()
//         {
//             return salary;
//         }
//     }
//     internal class Question8
//     {
//         private static void Main(string[] args)
//         {
//             Employee e1 = new Employee(1,"Mahesh",20000);
//             Employee e2 = new Employee(2,"Tejas",15000);
//             Employee e3 = new Employee(3,"Shreyas",40000);

//             Console.WriteLine($"Id: {e1.getId()}\t Name: {e1.getName()}\t Salary: {e1.getSalary()}");
//             Console.WriteLine($"Id: {e2.getId()}\t Name: {e2.getName()}\t Salary: {e2.getSalary()}");
//             Console.WriteLine($"Id: {e3.getId()}\t Name: {e3.getName()}\t Salary: {e3.getSalary()}");

//             e3.setName("Omkar");
//             Console.WriteLine(e3.getName());
//             e2.setName("a");  // Exception as name length cant be less than 3
//         }
//     }
// }
