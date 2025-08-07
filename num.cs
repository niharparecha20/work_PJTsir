using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class num
    {
        static void Main(string[] args)
        {
           // int k = 10;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j <= 3; j++)
                {
                    if (j % 2 == 0)
                    {
                        Console.Write("#");
                    }
                    else
                    {
                        Console.Write("*");
                    }
                }
                Console.WriteLine(); // Move to next line after each row
            }
        }
    }
}

