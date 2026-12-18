using Microsoft.EntityFrameworkCore;

public class MySqlService : IData_Base_Service
{
    private SampleContext? db;
    public MySqlService(SampleContext db)
    {
        this.db=db;
    }
    public Employee? AddEmployee(Employee employee)
    {
        db?.Employees.Add(employee);
        db?.SaveChanges();
        Console.WriteLine("Employee Added Successfully");
        return employee;
    }

    public Employee? Delete(int id)
    {
        Employee? employee = db?.Employees.Find(id);
        if (employee != null)
        {
            db?.Employees.Remove(employee);
            db?.SaveChanges();
            Console.WriteLine("Employee Deleted");
        }
        return employee;
    }


    public List<Employee>? Get_All_Employees()
    {
        return db?.Employees.Include((x)=>x.Department).ToList();  // eagar loading done by the include
    }

    public Employee? Get_By_Id(int id)
    {
        var Id = db?.Employees.Include(x=>x.Department).SingleOrDefault(x=>x.Id==id);
        return Id;
    }
    public IEnumerable<Department?>GetAllDepartment()
    {
        return db.Departments;
    }

    public Employee Update(Employee employeeChanges)
    {
        db.Entry(employeeChanges).State = EntityState.Detached;
        db.Update(employeeChanges);  // this is inbuilt method and different from the above update method
        db.SaveChanges();
        return employeeChanges;
    }
}