interface I1
{
    void A();
    public void display()
    {
        Console.WriteLine("I am default method");
    }
}
interface I2
{
    void B();
}
class C : I1, I2
{
    public void A()
    {
        Console.WriteLine("Implicit Implementation A");
    }
    void I1.A()
    {
        Console.WriteLine("Explicit Implementation A");
    }
    public void B()
    {
        Console.WriteLine("Implicit Implementation B");
    }
    public void B(int a)
    {
        Console.WriteLine(a);
    }
}
internal class Program
{
    private static void Main(string[] args)
    {
        C c = new C();
        c.A();  // implicit implementation 
        c.B();  // implicit implementation 
        I1 i1 = c;
        I2 i2 = c;

        i1.A(); // explicit implementation 
        i2.B(); // implicit implementation 
        c.B(10);
        i1.display();
        // c.display();   // error will come
    }
}

