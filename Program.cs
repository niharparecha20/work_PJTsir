using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i=1; i<=5; i++)
            {
                int k=i+1;
                for (int j = 1; j<=k; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
