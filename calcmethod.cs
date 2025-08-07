using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    internal class calcmethod
    {
        static int Add(int a, int b)//non static
        {
            return a + b;
        }  //can not use non-static members within static method
        static int Sub(int a, int b)//non static
        {
            return a - b;
        }
        static int Mul(int a, int b)//non static
        {
            return a * b;
        }
        static int Div(int a, int b)//non static
        {
            return a / b;
        }
        static void Main()//static
        {
            int a = 20; int b = 10;
            int ra;
            ra = Add(a, b);
            Console.WriteLine("addtion:" + ra);
            ra = Sub(a, b);
            Console.WriteLine("Subtraction:" + ra);
            ra = Mul(a, b);
            Console.WriteLine("Multiplication:" + ra);
            ra = Div(a, b);
            Console.WriteLine("Divsion:" + ra);
            
        }
    }
}
