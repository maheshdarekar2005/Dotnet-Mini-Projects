using System;

class Subscriber
{
    // event handler method
    static void handler()
    {
        Console.WriteLine("Event has Occured");
    }
    public static void Main()
    {
        Publisher pub = new Publisher();
        pub.SomeEvent += handler;
        pub.onSomeEvent();
        // pub.SomeEvent();  // this line will also give the error if event has written in Publisher class
        // pub.SomeEvent();  this line will give compile time error as only the publisher class can call the event method and not the      normal class 
    }
}