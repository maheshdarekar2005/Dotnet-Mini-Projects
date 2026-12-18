// using System;

// class Indexer
// {
//     public int Id
//     {
//         get;
//         set;
//     }
//     public String Name
//     {
//         get;
//         set;
//     }
//     public Indexer(int id,String name)
//     {
//         Id = id;
//         Name = name;
//     }
//     public Object this[int index]
//     {
//         get
//         {
//             if(index == 0)
//             {
//                 return Id;
//             }
//             else if(index == 1)
//             {
//                 return Name;
//             }
//             else
//             {
//                 return null;
//             }
//         }
//         set
//         {
//             if(index == 0)
//             {
//                 Id = Convert.ToInt32(value);

//             }
//             else if(index == 1)
//             {
//                 Name = value.ToString();
//             }
//         }
//     }
// }
// class Program
// {
//     private static void Main(String[] args)
//     {
//         Indexer i1 = new Indexer(1,"Mahesh");
//         Indexer i2 = new Indexer(2,"Tejas");
//         Indexer i3 = new Indexer(3,"Shreyas");

//         for(int i = 0; i < 2;i++)
//         {
//             Console.WriteLine(i1[i]);
//             Console.WriteLine(i2[i]);
//             Console.WriteLine(i3[i]);
//         }
//     }
// }