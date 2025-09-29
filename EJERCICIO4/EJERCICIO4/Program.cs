using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO4
{
    class Program
    {
        static void Main(string[] args)
        {
            int  CAP=0, OPCION=1 ;
            double H, ESTMAY = 0;
            string nac="", nacMAY="";
            while (OPCION==1)
            {
                Console.WriteLine("INGRESE LA NACIONALIDAD DEL DEPORTISTA");
                nac = Console.ReadLine().ToUpper();
                if (nac == "PERUANO")
                {
                    CAP++;
                }
                Console.WriteLine("INGRESE LA ALTURA DEL DEPORTISTA ( EN METROS) ");
                H = double.Parse(Console.ReadLine());
                if (H > ESTMAY)
                {
                    ESTMAY = H;
                    nacMAY = nac;
                }
                Console.WriteLine("¿DESEA INGRESAR MÁS DEPORTISTAS \n1.SI  \n2.NO");
                OPCION = int.Parse(Console.ReadLine());
                

                
            }
            Console.WriteLine("NACIONALIDAD DEL MÁS ALTO:" + nacMAY);
            Console.WriteLine("CANTIDAD DE DEPOSTISTAS PERUANOS: " + CAP);
            Console.ReadKey();
        }
    }
}
