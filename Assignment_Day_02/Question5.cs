//using System;
//using System.Collections.Generic;
//using System.Text;
///*
// * Q5. Create class  Employee with member variable id, firstname,lastname, middlename.
//Create 2 constructor 1. Which will initialised all member and 2. 
//Which will initialised only  id, firstname,lastname. 
//Create 2 object with different parameter. Print state of object using Tostring method.
// */

//namespace Assignment_Day_02
//{
//    class Employee
//    {
//        int id;
//        string firstname;
//        string lastname;
//        string middlename;
//        public Employee(int id,string firstname,string lastname,string middlename)
//        {
//            this.id = id;
//            this.firstname = firstname;
//            this.lastname = lastname;
//            this.middlename = middlename;
//        }
//        public Employee(int id, string firstname, string lastname)
//        {
//            this.id = id;
//            this.firstname = firstname;
//            this.lastname = lastname;
//        }
//        public override string ToString()
//        {
//            return $"Id:{id}, Firstname:{firstname},Lastname:{lastname}, Middlename:{middlename}";
//        }
//    }
//    internal class Question5
//    {
//        private static void Main(String[] args)
//        {
//            Employee e1 = new Employee(1, "Mahesh", "Darekar", "Haribhau");
//            Employee e2 = new Employee(2, "Mahesh", "Darekar");
//            Console.WriteLine(e1.ToString());
//            Console.WriteLine(e2.ToString());
//        }
//    }
//}
