// // create a class employee having member variable name and salary , length of name is min3 AND MAX15  amount of salary is MinLengthAttribute 10k max 15k write getter and setter and parameterised constructor create two object in first obj pass invalid data handle the exception and display proper error write display method to display to display name and salary

// using System;

// class Employee
// {
//     string? name;
//     double? salary;
//     public Employee(string name,double salary)
//     {
//         // if((name.Length<3 || name.Length>15) && (salary>10000 && salary < 15000))
//         // {
//         //     throw new Exception("Cant create object");
//         // }
//         // this.name=name;
//         // this.salary=salary;
//         Name=name;
//         Salary=salary;
//     }
//     public string? Name
//     {
//         get
//         {
//             return name;
//         }
//         set
//         {
//             if(value?.Length<3 || value?.Length>15)
//             {
//                 throw new Exception("Cant create object");
//             }
//             name=value;
//         }
//     }
//     public double? Salary
//     {
//         get
//         {
//             return salary;
//         }
//         set
//         {
//             if(value<10000 && value > 15000)
//             {
//                 throw new Exception("Salary must be greater than 10k and less than 15k");
//             }
//             salary=value;
//         }
//     }
//     public void display()
//     {
//         Console.WriteLine($"Name: {Name}\t Salary: {Salary}");
//     }
// }
// class Program1
// {
//     private static void Main(string[] args)
//     {
//         Employee? e1 = null;
//         try
//         {
//             e1 = new Employee("Mahesh",10001);
//             e1.display();
//             e1.Name="Om";
//             e1.Salary=120000;
//             e1.display();
//         }
//         catch(Exception e)
//         {
//             Console.WriteLine(e.Message);
//         }
        
//     }
// }