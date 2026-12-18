struct Point
{
    public int x;
    public int y;
    public Point()
    {
        
    }
    public Point(int x)
    {
        this.x = x;
    }
    internal void print()
    {
        Console.WriteLine($"X = {x} and Y = {y}");
    }
}
internal class Program
{
    static void Main(String[] args)
    {
        Console.WriteLine("Hello World");
        Point p = new Point();
        Point p1 = new Point(10);
        p.print();
        p1.print();
        int a = new int();
        a=10;
        Console.WriteLine(a);
    }
}