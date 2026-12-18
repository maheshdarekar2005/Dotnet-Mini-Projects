//using System;
//using System.Collections.Generic;
//using System.Text;
///*
// * Q4.  Create class  Employee with member variable id, name salary . 
// * Write parameterized constructor and initialized instance member. 
// * Write public static void PayTDS(Employee obj) which will deduct 10% TDS for all employee and reduce the salary.  
// * Create 3 object and print Id and Salary using ToString method.
// */

//namespace Assignment_Day_02
//{
//    class Employee
//    {
//        int id;
//        string name;
//        int salary;
//        public Employee(int id, string name, int salary)
//        {
//            this.id = id;
//            this.name = name;
//            this.salary = salary;
//        }
//        public int getSalary()
//        {
//            return salary;
//        }
//        public static void PayTDS(Employee obj)
//        {
//            obj.salary = (obj.salary) - obj.salary / 10;
//            Console.WriteLine($"The Salary with Deducted TDS is = {obj.salary}");
//        }
//        public string ToString()
//        {
//            return $"ID:{id}, Name:{name}, Salary:{salary}";
//        }
//    }
//    internal class Question4
//    {

//        private static void Main(String[] args)
//        {
//            Employee e1 = new Employee(1, "Mayur", 50000);
//            Employee e2 = new Employee(2, "Omkar", 30000);
//            Employee e3 = new Employee(3, "Mahesh", 10000);

//            Employee.PayTDS(e1);
//            Employee.PayTDS(e2);
//            Employee.PayTDS(e3);

//            Console.WriteLine(e1.ToString());
//            Console.WriteLine(e2.ToString());
//            Console.WriteLine(e3.ToString());
//        }
//    }
//}
