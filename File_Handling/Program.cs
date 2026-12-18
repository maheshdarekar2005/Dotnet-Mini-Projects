// using System;
// using System.IO;

// class WriteToFile
// {
//     static void Main(string[] args)
//     {
//         // Declaring FileStream variable
//         FileStream fout;

//         // Creating a file and opening it for writing
//         fout = new FileStream("tt.txt",
//                               FileMode.Create,
//                               FileAccess.Write);

//         // Write the alphabet to the file
//         for (char c = 'A'; c <= 'Z'; c++)
//         {
//             // Converts character into byte and writes it
//             fout.WriteByte((byte)c);

//             // Sends buffered data to the file
//             fout.Flush();
//         }

//         Console.WriteLine("data written");

//         Console.ReadKey();

//         // Closes the file
//         fout.Close();
//     }
// }