using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work_PJTsir
{
    /// <summary>
    /// this class import methods
    /// </summary>
    internal class swapmethod
    {
        /// <summary>
        /// used to share % value
        /// </summary>

        int a;
        
        /// <summary>
        /// This method is used to swap values of two variables
        /// </summary>
        /// <param name="a">First ref parameter or variable</param>
        /// <param name="b">Second ref parameter or variable</param>
        static void Swap(ref int a, ref int b)// a and b both are local variable 
        {
          
            //int temp = a;
            //a = b;
            //b = temp;
            // write another logic of swapping here
            //a=30 , b=20

            a = a + b; 
            b = a - b;
            a = a - b;
          
        }

        static void Main()
        {
            int a = 10; int b = 20;
            Console.WriteLine("Before swap : a = {0} and b = {1}", a, b);
            //Swap(a, b);//passing the args by value
            Swap(ref a, ref b);//
            Console.WriteLine("After swap : a = {0} and b = {1}", a, b);
        }
    }
}
