using System;
public class Account
{
    int id;
    string firstname;
    string lastname;
    string middlename;
    double balance;
    static double Interest_Rate = 0.07;
    static int count = 0;
    static Account()
    {
        Console.WriteLine("State Bank Of India [Lunch Ke Baad Aana]");
    }
    public Account(string firstname,string lastname,double balance):this (firstname,lastname,"",balance)
    {
        
    }
    public Account(string firstname,string lastname,string middlename,double balance)
    {
        count++;
        if (count > 3)
        {
            throw new Exception("Cannot Create More than 3 Objects");
        }
        if (firstname.Length < 3 || balance <= 0)
        {
            throw new Exception("Firstname Length should be more than 3 or Balance Should not be 0");
        }
        this.id=count;
        this.firstname=firstname;
        this.lastname=lastname;
        this.middlename=middlename;
        this.balance=balance;
    }
    public void deposit(double amount)
    {
        balance+=amount;
    }
    public void withdraw(double amount)
    {
        if (amount < balance)
        {
            balance-=amount;
        }
        else
        {
            throw new Exception("Insufficient Balance");   
        }
    }
    public static double payInt(Account obj)
    {
        obj.balance += obj.balance*Interest_Rate;
        return obj.balance*Interest_Rate;
    }
    public void display()
    {
        Console.WriteLine($"ID: {id},FirstName: {firstname}, Middlename: {middlename}, LastName:{lastname}, Balance: {balance}");
    }
}