internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Message m = new Message();
            List<Account> accounts = new List<Account>
        {
            new SavingAccount("Mahesh Darekar",10000),
            new CurrentAccount("Tejas Paigude",20000),
            new SavingAccount("Shreyas Patil",30000),
            new CurrentAccount("Ritesh Chidrawar",40000),
            new SavingAccount("Nishita Sable",50000)
        };
            foreach (var i in accounts)
            {
                i.GiveSalary += m.Email;
                i.GiveSalary += m.SMS;
            }
            foreach (var i in accounts)
            {
                try
                {
                    Console.WriteLine($"Id:{i.Id}");
                    Console.WriteLine($"Name:{i.Name}");

                    i.deposit_amount(1000);
                    i.withdraw_amount(50);
                    if (i is SavingAccount s)
                    {
                        double interest = SavingAccount.payInterest(s);
                        Console.WriteLine("Interest Received is : " + interest);
                    }
                    Console.WriteLine($"Balance:{i.Balance}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            try
            {
                accounts[0].withdraw_amount(60000);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            try
            {
                Account account = new SavingAccount("ABCD", 2394);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}