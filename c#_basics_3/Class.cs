using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c__basics_3
{
    internal class Class
    {
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
            PrintBookTitle("Clean Code");
        }
       

    }
}
