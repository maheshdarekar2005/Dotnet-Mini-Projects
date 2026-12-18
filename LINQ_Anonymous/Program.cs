using System;
using System.Linq;

class ProductInfo
{
    public String? Name{get;set;}
    public String? Description{get;set;}
    public int NumberInStock{get;set;}
    public override string ToString()
    {
        return String.Format("Name: {0}, Description: {1}, Stock: {2}", Name, Description, NumberInStock);
    }
}
class Entry
{

    static void Main(String[] args)
    {
        ProductInfo[] itemInStock = new[]
        {
            new ProductInfo{Name = "Mac's Coffee",Description = "Coffee with Teeth", NumberInStock = 24},  
            new ProductInfo{Name = "Milk Maid Milk",Description = "Milk cow's love", NumberInStock = 100},  
            new ProductInfo{Name = "Pure Silk Tofu",Description = "Bland as Possible", NumberInStock = 24},  
            new ProductInfo{Name = "Cruchy Props",Description = "Cheezy,Peppery goodness", NumberInStock = 22},  
            new ProductInfo{Name = "RipOff Water",Description = "From the tap your wallet", NumberInStock = 100},  
            new ProductInfo{Name = "Classic Walpo Pizza",Description = "Everyone Loves Pizza!", NumberInStock = 73},  
        };
        // Question 1 
        var allProducts = from i in itemInStock select i;
        foreach(var i in allProducts)
        {
            Console.WriteLine(i + "\t");
        }
        // Question 2
        //var allProductName = from n in itemInStock where name == name.Name select i;
        var allProductName = itemInStock
                            .Select(name => name.Name); 
        foreach(var i in allProductName)
        {
            Console.WriteLine(i + "\t");
        } 

        // Question 3
        var allProductPartOfData = itemInStock
                                   .Select(a => new {a.Name,a.Description});
        foreach(var i in allProductPartOfData)
        {
            Console.WriteLine(i + "\t");
        }
        Console.WriteLine("-----");
        // Question 4 = 
        var allProductPartOfDataStock100 = itemInStock
                                           .Where(x => x.NumberInStock == 100)
                                           .Select(x => new{x.Name,x.Description});
        foreach(var i in allProductPartOfDataStock100)
        {
            Console.WriteLine(i + "\t");
        }
        Console.WriteLine("-----");

        // Question 5 = 
        var allProductNameFirstLetterS = itemInStock
                                         .Where(x => x.Name.Contains('s'))
                                         .OrderBy(x => x.Name)
                                         .Select(x => x.Name);

        foreach(var i in allProductNameFirstLetterS)
        {
            Console.WriteLine(i + "\t");
        }
        Console.WriteLine("-----");

        // Question 6 =
        var allProductNameFirstLetterSdesc = itemInStock
                                         .Where(x => x.Name.Contains('s'))
                                         .OrderByDescending(x => x.Name)
                                         .Select(x => x.Name);

        foreach(var i in allProductNameFirstLetterSdesc)
        {
            Console.WriteLine(i + "\t");
        }
        Console.WriteLine("-----"); 

        // Question 7 = 
        var countAllStock100 = itemInStock
                                .Where(x => x.NumberInStock < 100)
                                .Count();
         Console.WriteLine(countAllStock100);     
        Console.WriteLine("-----"); 
         // Question 8 =
         var maxStock = itemInStock
                        .Max(x => x.NumberInStock);
         Console.WriteLine("MAX = " + maxStock); 
         Console.WriteLine("-----");

         var minStock = itemInStock
                        .Min(x => x.NumberInStock);
         Console.WriteLine("MIN = " + minStock); 
         Console.WriteLine("-----");

         var avgStock = itemInStock
                        .Average(x => x.NumberInStock);
         Console.WriteLine("AVG = " + avgStock); 
         Console.WriteLine("-----");                             
    }
}