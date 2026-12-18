using System.Collections.Generic;
using System.Linq;

internal class EmployeeService : Irepository
{
    public static List<Employee> list = new List<Employee>();
    /*{
        new Employee()
        {
            ID = 1,
            Name = "Mahesh",
            Gender = "Male",
            Salary = 10000
        }
    };*/
    public void Add(Employee e)
    {
        e.ID = list.Count>0?list.Max(emp => emp.ID)+1:1;
        list.Add(e);
    }
    public List<Employee> display() 
        {
           return  list.ToList();
        }

        public Employee? Getemp(int id)
        { 
            Employee employee = list.Where<Employee>((e) => e.ID == id).FirstOrDefault();
            return employee;
        }

        public List<Employee> Getemp(string Name)
        {
            //var r= (from g in list where g.Name == Name select g).ToList();
            //var er= list.Where((e)=>e.Name == Name).ToList();
            List < Employee > listname = list.FindAll(e => e.Name == Name);
            return listname;
        }

        public void remove(int id)
        {
            // var result=  (from g in list where g.ID == id select g).FirstOrDefault() ;
            // var lresult=  list.Where<Employee>((e)=>e.ID == id).FirstOrDefault();
            Employee employee = list.Find(e => e.ID == id);
            list.Remove(employee);
        }
        public void update(int id, string name)
        {   
            Employee employee = list.Find(e => e.ID == id);
            if (employee != null) 
            employee.Name = name;
        }
    
}