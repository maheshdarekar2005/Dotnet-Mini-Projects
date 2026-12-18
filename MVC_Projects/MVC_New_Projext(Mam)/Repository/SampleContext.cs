using Microsoft.EntityFrameworkCore;

public class SampleContext : DbContext
{
    public SampleContext(DbContextOptions<SampleContext> options) : base(options)
    {
        
    }
    public DbSet<Employee>Employees{get;set;}
    public DbSet<Department>Departments{get;set;}
}