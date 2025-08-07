using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class @operator
    {
        static void Main(string[] args)
        {
            int a = 5;
            int b = 5;
            int res = ++a + b++ + b++ + a++ + ++a + ++b + a++ + b++;            

            Console.WriteLine(res); 
        }
    }
}
