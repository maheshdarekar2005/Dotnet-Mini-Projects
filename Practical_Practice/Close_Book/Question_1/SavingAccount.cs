public class SavingAccount : Account
{
    static double interestRate = 0.1;
    public SavingAccount(String? name, double balance) : base(name, balance)
    {

    }
    const double min_balance = 1000;
    public override void withdraw_amount(double amt)
    {
        if (Balance - amt > min_balance)
        {
            Balance -= amt;
            giveNotification(amt, Balance);
        }
        else if (amt <= 0)
        {
            throw new Exception("Invalid withdrawal amount");
        }
        else
        {
            throw new InsufficeentBalanceException(Name,amt,Balance);
        }
    }
    public static double payInterest(SavingAccount savingAccount)
    {
        double interest = savingAccount.Balance * interestRate;
        return interest;
    }
}