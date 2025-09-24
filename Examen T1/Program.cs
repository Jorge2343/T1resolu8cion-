using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_T1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
                int inicio, fin;
                int suma = 0;
                int contador = 0;

                // Pedir al usuario el rango
                Console.Write("Ingrese el número inicial: ");
                inicio = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el número final: ");
                fin = int.Parse(Console.ReadLine());

                for (int i = inicio; i <= fin; i++)
                {
                    if (i % 2 == 0 && (i < 150 || i > 176))
                    {
                        suma += i;
                        contador++;
                    }
                }

                Console.WriteLine("\nCantidad de números pares sumados: " + contador);
                Console.WriteLine("La suma total es: " + suma);
                Console.ReadLine(); // pausa para ver el resultado
            



        }
    }
}

