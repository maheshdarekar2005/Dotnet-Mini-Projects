using Microsoft.EntityFrameworkCore;

public class CustomerService : ICustomerService
{
    private SampleContext db;
    public CustomerService(SampleContext db)
    {
        this.db=db;
    }
    public List<Customer> Get_All_Customers()
    {
        return db.Customers.ToList();
    }
}