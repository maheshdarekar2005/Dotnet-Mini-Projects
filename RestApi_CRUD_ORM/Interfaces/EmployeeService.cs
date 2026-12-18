using Microsoft.EntityFrameworkCore;

public class EmployeeService : IEmployeeService
{
    private SampleContext db;
    public EmployeeService(SampleContext db)
    {
        this.db = db;
    }
    public Employee? Add(Employee employee)
    {
        var obj= db.Add(employee);
        db.SaveChanges();
        return employee;
    }

    public Employee? Delete(int id)
    {
        var obj = db.Employees.SingleOrDefault(x=>x.EmployeeId==id);
        db.Remove(obj);
        db.SaveChanges();
        return obj;
    }

    public IEnumerable<Department> getAllDepartment()
    {
        // var obj = db.Employees.Include(x=>x.Department);
        // return obj;
        return db.Departments;
    }

    public IEnumerable<Employee> getAllEmployee()
    {
        var obj = db.Employees.Include(x=>x.Department).ToList();
        return obj;
    }

    public Employee? GetEmployee(int id)
    {
        var obj = db.Employees.SingleOrDefault(x=>x.EmployeeId==id);
        return obj;
    }

    public Employee? Update(int id,Employee employee)
    {
        var obj = db.Employees.SingleOrDefault(x=>x.EmployeeId==id);
        if(obj != null)
        {
            db.Entry(obj).State = EntityState.Modified;
            db.Update(obj);
            db.SaveChanges();
        }
        return obj;
    }
}