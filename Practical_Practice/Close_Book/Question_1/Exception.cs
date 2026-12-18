public class InsufficeentBalanceException : Exception
{
    public InsufficeentBalanceException(String? name,double amt,double balance):base("Insufficient Balance")
    {
        String? data = $"Name:{name}\t Withdraw Amount:{amt}\t Balance{balance}\t Date:{DateTime.Now}";
        File.AppendAllText("Transactions.txt",data);
    }
}