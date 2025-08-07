using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class table
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 1000; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    int m = i * j;
                    Console.WriteLine(i + "*" + j + "=" + m);
                }
                Console.WriteLine();
            }
        }
    }
}
