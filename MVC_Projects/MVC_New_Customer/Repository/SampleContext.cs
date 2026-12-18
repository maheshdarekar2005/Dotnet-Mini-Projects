using Microsoft.EntityFrameworkCore;

public class SampleContext : DbContext
{
    public SampleContext(DbContextOptions<SampleContext> options) : base(options)
    {
        
    }
    public DbSet<Customer>Customers{get;set;}
}