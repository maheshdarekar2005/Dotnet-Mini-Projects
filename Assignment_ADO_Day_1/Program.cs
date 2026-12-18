/*
Create class employee with member Id , EmpName salary and DetId
Create class Department with member DetId  DeptName[ADV, HR, ADMIN]
Create array of each class and store 6 object
Write query and display EmpName and name of Department
*/
internal class Program
{
    private static void Main(string[] args)
    {
        Employee[] emp = new Employee[]
        {
            new Employee{ID=1,Name="Mahesh",Salary=1000,DeptId=10},
            new Employee{ID=2,Name="Tejas",Salary=1000,DeptId=10},
            new Employee{ID=3,Name="Shreyas",Salary=1000,DeptId=20},
            new Employee{ID=4,Name="Nishita",Salary=1000,DeptId=20},
            new Employee{ID=5,Name="Ritesh",Salary=1000,DeptId=30},
            new Employee{ID=6,Name="James",Salary=1000,DeptId=30},
        };
        Department[] dept = new Department[]
        {
            new Department{DeptId=10,DeptName="ADV"},    
            new Department{DeptId=20,DeptName="Admin"}, 
            new Department{DeptId=30,DeptName="HR"},  
        };
        // one way = 
        /*var query = emp.Join(dept,
                            x => x.DeptId,
                            y => y.DeptId,
                            (x, y) => new { EmpName = x.Name, DeptName = y.DeptName });
        
        foreach(var i in query)
        {
            Console.WriteLine(i);
        }*/
        // 2nd way = 
        var query1 = from i in emp
                     join a in dept
                     on i.DeptId equals
                     a.DeptId 
                     select new {Name = i.Name,DeptName = a.DeptName};
        /*foreach(var i in query1)
        {
            Console.WriteLine(i);
        }*/

        EmployeeGroupBy[] empgp = new EmployeeGroupBy[]
        {
            new EmployeeGroupBy{ID=1, Name="Raj", DeptName="HR" },
            new EmployeeGroupBy{ID=2, Name="Raja", DeptName="HR" },
            new EmployeeGroupBy{ID=3, Name="Rajani", DeptName="ADV" },
            new EmployeeGroupBy{ID=4, Name="Kavita", DeptName="MKT" },
            new EmployeeGroupBy{ID=5, Name="Vidya", DeptName="MKT" },
            new EmployeeGroupBy{ID=6, Name="Ganesh", DeptName="HR" },
            new EmployeeGroupBy{ID=7, Name="Mohan", DeptName="MKT" },
        };

        var DeptWise = empgp.GroupBy(x => x.DeptName);
        foreach(var i in DeptWise)
        {
            Console.WriteLine(i.Key);
            foreach(var a in i)
            {
                Console.WriteLine(a.Name +" " + a.DeptName);
            }
        }
    }
}
