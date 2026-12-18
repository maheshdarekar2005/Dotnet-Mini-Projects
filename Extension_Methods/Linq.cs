// using System;

// class Linq
// {
//     public static void QueryOverStrings()
//         {
//             // Assume we have an array of strings.
//             string[] currentVideoGames = { "Morrowind", "Uncharted 2", "Fallout 3", "Daxter", "System Shock 2" };

//             // Build a query expression to find the items in the array
//             // that have an embedded space.

//             IEnumerable<string> subset = from g in currentVideoGames
//                                          where g.Contains(" ")
//                                          orderby g
//                                          select g;


//             // Print out the results.
//             foreach (string s in subset)
//                 Console.WriteLine("Item: {0}", s);
//         }

// }
// class Program
// {
//     static void Main(String[] args)
//     {
//         Linq.QueryOverStrings();
//     }
// }

// //  static void QueryStringsWithEnumerableAndLambdas2()
// //         {
// //     Console.WriteLine("***** Using Enumerable / Lambda Expressions (version 2) *****");

// // string[] currentVideoGames = {"Morrowind", "Uncharted 2","Fallout 3", "Daxter", "System Shock 2"};

// //             // Break it down!
// //             var gamesWithSpaces = currentVideoGames.Where(game => game.Contains(" "));
// //             Console.WriteLine("-----1" + gamesWithSpaces);//-----1System.Linq.Enumerable+WhereArrayIterator`1[System.String]

// //             var orderedGames = gamesWithSpaces.OrderBy(game => game);
// //             Console.WriteLine("-----2" + orderedGames);////-----2System.Linq.OrderedEnumerable`2[System.String,System.String]

// //             var subset = orderedGames.Select(game => game);
// //             Console.WriteLine("-----3" + subset);//-----3System.Linq.Enumerable+WhereSelectEnumerableIterator`2[System.String,System.String]

// //             foreach (var game in subset)
// //                 Console.WriteLine("Item: {0}", game);
// //             Console.WriteLine();
// //         }


