using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO2
{
    class Program
    {
        static void Main(string[] args)
        {
            int NUM = 1;
            int N = 2;
         
            while (NUM <= 8)
            {
                Console.WriteLine(NUM + " ");
                NUM += 2;
                if (NUM == 9)
                {
                    NUM = NUM - 1;
                }
            }
            Console.ReadKey();           
        }
    }
}
