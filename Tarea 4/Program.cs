using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            string[] frutas = { "manzana", "banana", "cereza", "durazno" };
            foreach (string mostrar_fruta in frutas)
            {
                Console.WriteLine(mostrar_fruta);
            }
            // objeto =     0   1   2   3   4   5   6
            int[] tren = { 11, 12, 13, 14, 15,16,17 };
            Console.WriteLine(tren[4]);
            //arrego donde el usuario ingrese valores
            Console.Write("Ingrese la cantidad de vagones disponibles en el tren: ");
            int cantidad_vagones = int.Parse(Console.ReadLine());

            //definir el arreglo
            int[] conjunto = new int[cantidad_vagones];
            //llenar los datos del arreglo
            for (int i = 0; i<cantidad_vagones; i++)
            {
                Console.Write("Ingrese la serie del vagon en enteros: ");
                //alamacenar el valor ingresado en el arreglo

                conjunto[i] = int.Parse(Console.ReadLine());
            }

            //impresion de las series de los vagones conteniddos dentro del arreglo

            for (int i = 0; i < cantidad_vagones; i++)
            {
                Console.WriteLine("La serie del vagon {0} es: {1}", i + 1, conjunto[i]);
            }
            /*/

            int personas;
            int altura;

            int mas180 = 0;
            int entre180y170 = 0;
            int entre170y160 = 0;
            int menos160 = 0;

            Console.WriteLine("Ingrese la cantidad de personas:");
            personas = int.Parse(Console.ReadLine());

            for (int i = 0; i < personas; i++)
            {
                Console.WriteLine("Ingrese la altura en cm:");
                altura = int.Parse(Console.ReadLine());

                if (altura > 180)
                {
                    mas180++;
                }
                else if (altura >= 170)
                {
                    entre180y170++;
                }
                else if (altura >= 160)
                {
                    entre170y160++;
                }
                else
                {
                    menos160++;
                }
            }

            Console.WriteLine("Mayores de 180: " + mas180);
            Console.WriteLine("Entre 180 y 170: " + entre180y170);
            Console.WriteLine("Entre 170 y 160: " + entre170y160);
            Console.WriteLine("Menores de 160: " + menos160);


        }
    }
}
