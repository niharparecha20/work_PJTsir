using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class outdemo
    {
        static void change(ref int a, ref int b)
        {
            a = 100;
            b = 200;
        }
        static void Update(out int x, out  int y)
        {
            x = 100;
            y = 200;
        }
        static void Main()
        {
            int a = 10, b = 20;
            int x = 10, y = 20;
            Console.WriteLine("Before change : a = {0} and b = {1} ", a, b);
            change(ref a, ref b);
            Console.WriteLine("after change : a = {0} and b = {1} ", x, y);

            Console.WriteLine("Before change : a = {0} and b = {1} ", a, b);
            Update(out x, out y);
            Console.WriteLine("after update: a = {0} and b = {1}", x, y);
            



        }


    }
}
