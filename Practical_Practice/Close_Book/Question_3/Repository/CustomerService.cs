public class CustomerService : ICustomerRepository
{
    static int getId=0;
    static List<Customer>custList;
    static CustomerService()
    {
        custList = new List<Customer>
        {
            new Customer()
            {
                Id = ++getId,Name="Mahesh",Location="Ahilyanagar",MobileNo=8767329330,BillAmt=10
            },
            new Customer()
            {
                Id = ++getId,Name="Tejas",Location="Pune",MobileNo=8767329330,BillAmt=20
            },
            new Customer()
            {
                Id = ++getId,Name="Shreyas",Location="Mumbai",MobileNo=8767329330,BillAmt=30
            }    
        };
    }

    public Customer Create(Customer customer)
    {
        customer.Id=++getId;
        custList.Add(customer);
        return customer;
    }

    public Customer Delete(int id)
    {
        var obj = custList.SingleOrDefault(x=>x.Id==id);
        if(obj != null)
        {
            custList.Remove(obj);
        }
        return obj;
    }

    public IEnumerable<Customer> GetAll()
    {
        return custList;
    }

    public Customer GetId(int id)
    {
        var obj = custList.SingleOrDefault(x=>x.Id==id);
        if (obj != null)
        {
            return obj;
        }
        return null;
    }

    public Customer Update(int id, Customer customer)
    {
        var obj = custList.SingleOrDefault(x=>x.Id==id);
        if(obj != null)
        {
            obj.Name=customer.Name;
            obj.Location=customer.Location;
            obj.MobileNo=customer.MobileNo;
            obj.BillAmt=customer.BillAmt;
        }
        return obj;
    }
}