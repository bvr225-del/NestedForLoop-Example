using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NestedForLoop_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * for loop   Syntax:-
============================================================
for (initialization; condition; increment(i++) or decrement(i--))
{
Statements;
}
==============================================================
            */
            //for (initialization; condition; increment(i++) or decrement(i--))
            Console.WriteLine("nested for loop example started");
            for (int i = 1; i <= 3; i++)//outer for loop
            {
                for (int j = 1; j <= 3; j++)//inner for loop
                {
                    Console.WriteLine(i + " " + j);
                }
            }
            Console.WriteLine("nested for loop example ended");

            Console.WriteLine("Nested while loop example started");
            int k = 1;//intial value assign here
            while (k <= 3)//Inner while loop
            {
                int l = 1;//intial value assign here
                while (l <= 3)//outer while loop
                {

                    Console.WriteLine(k + " " + l);
                    l++;//increment the value
                }
                k++;//increment the value
            }
            Console.WriteLine("Nested while loop example ended");


            /*output:
*           
**
***
****
*****

*/
            Console.WriteLine("*program started");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            Console.WriteLine("*program ended");

            Console.ReadLine();
        }
    }
}
