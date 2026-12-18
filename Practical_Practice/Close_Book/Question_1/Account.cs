public delegate void Mydelegate(double amt,double balance);
abstract public class Account
{
    public event Mydelegate? GiveSalary;
    readonly int id;
    static int getId;
    static int maxCount;
    String? name;
    double balance;
    static Account()
    {
        Console.WriteLine("Bank Name : Bank Of Baroda");
    }
    public Account(String? name,double balance)
    {
        if(maxCount>=6)
        {
            throw new Exception("Name must have at least 2 or max 15 characters");
        }
        id = ++getId;
        Name = name;
        Balance = balance;
        ++maxCount;
    }
    public int Id
    {
        get
        {
            return id;
        }
    }
    public String? Name
    {
        get
        {
            return name;
        }
        set
        {
            if(name?.Length<2 || name?.Length > 15)
            {
                throw new Exception("Name must contain 2 to 15 characters");
            }
            name = value;
        }
    }
    public double Balance
    {
        get
        {
            return balance;
        }
        protected set
        {
            balance = value;
        }
    }
    public void deposit_amount(double amt)
    {
        Balance += amt;
        giveNotification(amt,Balance);
    }
    public abstract void withdraw_amount(double amt);
    public void giveNotification(double amt,double balance)
    {
        GiveSalary(amt,balance);
    }
}