using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO3
{
    class Program
    {
        static void Main(string[] args)
        {
            int edad, cantPeMen = 0, cantPeMay = 0, cantPer,i=1;
            double peso, promPesMen = 0, promPesMay = 0, totMayPe = 0;
            double totPesMen = 0;
            Console.WriteLine("ingrese la cantidad de personas");
            cantPer = int.Parse(Console.ReadLine());
            while (i<=cantPer)
            {
                Console.WriteLine("ingrese la edad");
                edad = int.Parse(Console.ReadLine());
                Console.WriteLine("INGRESE EL PESO");
                peso = double.Parse(Console.ReadLine());
                if (edad < 18)
                {
                    cantPeMen++;
                    totPesMen = totPesMen + peso;//acumulador
                    promPesMen = totPesMen / cantPeMen;
                }
                else
                {
                    cantPeMay++;
                    totMayPe = totMayPe + peso;
                    promPesMay = totMayPe / cantPeMay;
                }
                i++;

            }
            Console.WriteLine("\n MOSTRANDO RESULTADOS");
            Console.WriteLine("\n PROMEDIO DE PESOS MENORE: " + promPesMen);
            Console.WriteLine("\n PROMEDIO DE PESOS MAYORES: " + promPesMay);
        }
    }
}
