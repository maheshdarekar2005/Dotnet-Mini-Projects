using System;
using System.Collections.Generic;

class Program
{
    private static void Main(string[] args)
    {
        // Account a1 = null;
        // SavingAccount s1 = null;
        // CurrentAccount aa1 = null;
        Message m = new Message();
        // Account a = new Account();
        SavingAccount s1 = new SavingAccount("Mahesh",20000);
        CurrentAccount c1 = new CurrentAccount("Tejas",25000);

        List<Account>list = new List<Account>();
        list.Add(s1);
        list.Add(c1);

        // s1.withdrawdelegate += m.email;
        // s1.withdrawdelegate += m.mobilesms;

        // c1.withdrawdelegate += m.email;
        // c1.withdrawdelegate += m.mobilesms;
        foreach (Account i in list)
        {
            i.withdrawdelegate += m.email;
            i.withdrawdelegate += m.mobilesms;
            i.withdraw(4000);
        }

        // s1.withdraw(2000);
        // c1.withdraw(3000);

        /*try
        {
            a1 = new Account("Mahesh Darekar", 10000);
            a1.withdraw(100000);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        try
        {
            s1 = new SavingAccount("Tejas Darekar", 10000);
            s1.deposit(2000);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        try
        {
            aa1 = new CurrentAccount("Shreyas Patil", 30000);
            aa1.withdraw(20000000);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        // Calculate interest
        if (a1 != null)
            Account.calculateInterest(a1);

        if (s1 != null)
            Account.calculateInterest(s1);

        if (aa1 != null)
            Account.calculateInterest(aa1);

        // Display
        if (a1 != null)
            a1.display();

        if (s1 != null)
            s1.display();

        if (aa1 != null)
            aa1.display();

        string s1222 = new string("Hello");
        // Console.WriteLine(s1222);*/


        // Account[] acc = new Account[3];
        // Message m = new Message();
        // acc[0] = new SavingAccount("Mahesh",20000);
        // acc[1] = new CurrentAccount("Tejas",25000);
        // acc[2] = new SavingAccount("Shreyas",30000);

        // for(int i = 0; i < acc.Length; i++)
        // {
        //     acc[i].withdrawdelegate+=m.email;
        //     acc[i].withdrawdelegate+=m.mobilesms;
        // }
        // acc[0].withdraw(1000);
        // acc[1].withdraw(2000);
        // acc[2].withdraw(3000);
    }
}