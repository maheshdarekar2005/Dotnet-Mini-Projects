public class CurrentAccount : Account
{
    public CurrentAccount(String? name,double balance) : base(name, balance)
    {
        
    }
    public override void withdraw_amount(double amt)
    {
        Balance -= amt;
        giveNotification(amt,Balance);
    }
}