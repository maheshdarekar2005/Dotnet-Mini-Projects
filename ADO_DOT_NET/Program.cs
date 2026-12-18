using CAmysql;
using Microsoft.Extensions.Configuration;

internal class Program
{
    private static IConfiguration? _iconfiguration;
    static void Main(string[] args)
    {
        GetAppSettingsFile();
        // Printproduct();
        // StrongAdd();
        Delete(10);
        StronglyDisplay();
    }
    static void GetAppSettingsFile()
    {
        var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        _iconfiguration = builder.Build();
        Console.WriteLine(Directory.GetCurrentDirectory());
        Console.WriteLine(_iconfiguration.GetConnectionString("Default"));
    }
    static void Printproduct()
    {
        Productlayer obj = new Productlayer(_iconfiguration);
        //obj.Products();
        //obj.product_insert();
        // Console.WriteLine("Total Products = " + obj.Product_cnt);
        // obj.Products();
        String  s = "I";
        // String s = "I';delete from product;Select * from product where Name like 'I";
        // obj.displayproduct(s);
        obj.displayproduct(s);
    }

    static void StronglyDisplay()
    {
        ProductCrud pcrud = new ProductCrud(_iconfiguration);
        List<product> products = pcrud.GetProducts;
        foreach(var i in products)
        {
            Console.WriteLine($"Id: {i.Id} || Name: {i.name} || Price: {i.price} || Quantity: {i.qty}");
        }
    }
    static void StrongAdd()
    {
        ProcedureAdd add = new ProcedureAdd(_iconfiguration);
        product p1 = new product()
        {
            name = "ASUS TUF GAMING",
            price = 100000,
            qty = 25, 
        };
        add.AddData(p1);
    }
    static void Delete(int id)
    {
        ProcedureAdd padd = new ProcedureAdd(_iconfiguration);
        padd.Del(id);
    }









    /*static void PrintCountries()
    {
        string s = "R";

      //  string s = "R';delete from Employees;Select * from Employees where Name like 'R";

        Productlayer EmpDAL = new EmpDAL(_iconfiguration);
        EmpDAL.displayproduct(s);

        Console.WriteLine("Press any key to stop.");
        Console.ReadKey();
    }*/
}