using Microsoft.EntityFrameworkCore;

public class EmployeeService
{
    private readonly SampleContext? db;
    public EmployeeService()
    {
        db = new SampleContext();
    }
    public void InsertEmp(Employee emp)
    {
        db?.Add(emp);
        db?.SaveChanges();
        Console.WriteLine("Emlployee Added");
    }
    public ICollection<Employee>?GetAllEmp()
    {
        return db?.Employees.Include(x=>x.Department).ToList();
    }
    public Employee? GetById(int id)
    {
        return db?.Employees.SingleOrDefault(x => x.Id==id);
    }
    public ICollection<Employee>? GetByName(String? name)
    {
        return db?.Employees.Include(x => x.Department)
        .Where(y=>y.Name==name)
        .ToList();
    }
    public void DeleteById(int id)
    {
        var delid = db?.Employees.SingleOrDefault(x=>x.Id==id);
        db?.Remove(delid);
        db?.SaveChanges();
        Console.WriteLine("Employee Deleted Successfully");
    }
    public void UpdateEmp(int id,Employee emp)
    {
        var empid = db?.Employees.SingleOrDefault(x=>x.Id==id);
        if(emp != null)
        {
            db?.Entry(empid).State = EntityState.Detached;
            emp.Id = id;
            db?.Update(emp);
            db?.SaveChanges();
        }
        else
        {
            Console.WriteLine("Employee Not Found");
        }
    }
}