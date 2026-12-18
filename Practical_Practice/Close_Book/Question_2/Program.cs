internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Message m = new Message();
            Employee[] arr = new Employee[6];
            arr[0] = new PermenantEmp("Mahesh ", 20000);
            arr[1] = new PermenantEmp("Tejas ", 20000);
            arr[2] = new TempEmp("Ritesh ", 20000);
            arr[3] = new TempEmp("Shreyas ", 20000);
            arr[4] = new TempEmp("Nishita ", 20000);
            arr[5] = new PermenantEmp("Shibham ", 20000);

            for(int i = 0; i < arr.Length; i++)
            {
                arr[i].mydelegate1 += m.SMS;
                arr[i].mydelegate1 += m.Email;
            }
            foreach(var i in arr)
            {
                i.calculateSalary();
                try
                {
                    i.giveBonus();
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}