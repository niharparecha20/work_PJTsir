using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class pattern
    {
        static void Main(string[] args)
        {
           // int j = 1;

            for (int i = 1;i<=9;i++)
            {
                int k = i <= 5 ? i : 10 - i;
                
                for(int j=1; j<=k; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();

            }
        }
    }
}
