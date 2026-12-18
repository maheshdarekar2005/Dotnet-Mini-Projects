using System;

public class Message
{
    public void email(double amt,double balance,String? name)
    {
        Console.WriteLine($"Email: Amount Withdrawn: {amt}\t Balance Remaining: {balance}\t Name of Account Holder: {name}");
    }
    public void mobilesms(double amt,double balance,String? name)
    {
        Console.WriteLine($"Mobile SMS: Amount Withdrawn: {amt}\t Balance Remaining: {balance}\t Name of Account Holder: {name}");
    }
}