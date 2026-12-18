public interface ICustomerRepository
{
    public IEnumerable<Customer> GetAll();
    public Customer Create(Customer customer);
    public Customer GetId(int id);
    public Customer Delete(int id);
    public Customer Update(int id,Customer customer);
}