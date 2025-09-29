using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO1
{
    class Program
    {
        static void Main(string[] args)
        {//While debe tener un valor de inicio
            int N=1;
            while (N > 0) 
            {
                Console.WriteLine("INGRESE UN NÚMERO");
                N = int.Parse(Console.ReadLine());
                if (N % 2 == 0)
                {
                    Console.WriteLine("EL NÚMERO ES PAR");

                }
                else
                {
                    Console.WriteLine("EL NÚMERO ES IMPAR");
                }
            }
            Console.ReadKey();
        }
    }
}
