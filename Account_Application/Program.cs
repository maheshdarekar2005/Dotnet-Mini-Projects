using System;
class Program
{
    private static void Main(string[] args)
    {
        Account a1 = new Account("Mahesh","Darekar",5);
        Account a2 = new Account("Mahesh", "Haribhau" ,"Darekar",100000);
        Account a3 = new Account("Abdkfj","Chdeygf",10);
        // Account a4 = new Account("vsjkhv","fskjh",5465840);

        a1.display();
        a2.display();
        // a1.deposit(100);
        a1.display();
        a1.withdraw(10);
        a1.display();

        a2.deposit(500);
        a2.display();
        a2.withdraw(560);
        a2.display();
        a3.display();
        // a4.display();
    }
}