using System;
using System.IO;

class ShowFile
{
    static void Main(string[] args)
    {
        int i;
        FileStream fin;
        fin = new FileStream("demo.txt", FileMode.Open, FileAccess.Read);

        // Read bytes until EOF is encountered. 
        do
        {
            i = fin.ReadByte();
            if (i != -1)
                Console.Write((char)i);
        } while (i != -1);

        fin.Close();
    }
}
