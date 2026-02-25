using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOFINALL
{
    public class Determinantes
    {
        public static void Ejecutar() /* Este es un metodo, lo creamos para que el codigo sea mas organizado. Este ejecuta un codigo en especifico
                                       * y lo ponemos en publico para que se pueda ejecutar desde otras clases. */
        {
            Console.WriteLine("Ingrese el tamaño de la matriz (2 o 3):");
            int tamaño = Convert.ToInt32(Console.ReadLine());

            if (tamaño != 2 && tamaño != 3)
            {
                Console.WriteLine("Solo se permite 2x2 o 3x3.");
                return;
            }

            int[,] matriz = new int[tamaño, tamaño];

            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    Console.WriteLine("Ingrese valor [" + i + "," + j + "]");
                    matriz[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    Console.WriteLine("Ingrese valor [" + i + "," + j + "]");
                    matriz[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    Console.Write(matriz[i, j] + " ");
                }
                Console.WriteLine();
            }

            if (tamaño == 2)
            {
                int a = matriz[0, 0];
                int b = matriz[0, 1];
                int c = matriz[1, 0];
                int d = matriz[1, 1];

                int primis = a * d;
                int segundis = b * c;

                Console.WriteLine("\nProcedimiento:\n");

                Console.WriteLine("(" + a + " x " + d + ") = " + primis);
                Console.WriteLine("(" + b + " x " + c + ") = " + segundis);

                int det = primis - segundis;

                Console.WriteLine("\nDeterminante = " + primis + " - " + segundis + " = " + det);
            }


            else if (tamaño == 3)
            {
                int d1 = matriz[0, 0] * matriz[1, 1] * matriz[2, 2];
                int d2 = matriz[0, 1] * matriz[1, 2] * matriz[2, 0];
                int d3 = matriz[0, 2] * matriz[1, 0] * matriz[2, 1];

                int s1 = matriz[0, 2] * matriz[1, 1] * matriz[2, 0];
                int s2 = matriz[0, 0] * matriz[1, 2] * matriz[2, 1];
                int s3 = matriz[0, 1] * matriz[1, 0] * matriz[2, 2];

                Console.WriteLine("\nProcedimiento:\n");

                Console.WriteLine(matriz[0, 0] + "x" + matriz[1, 1] + "x" + matriz[2, 2] + " = " + d1);
                Console.WriteLine(matriz[0, 1] + "x" + matriz[1, 2] + "x" + matriz[2, 0] + " = " + d2);
                Console.WriteLine(matriz[0, 2] + "x" + matriz[1, 0] + "x" + matriz[2, 1] + " = " + d3);

                Console.WriteLine();

                Console.WriteLine(matriz[0, 2] + "x" + matriz[1, 1] + "x" + matriz[2, 0] + " = " + s1);
                Console.WriteLine(matriz[0, 0] + "x" + matriz[1, 2] + "x" + matriz[2, 1] + " = " + s2);
                Console.WriteLine(matriz[0, 1] + "x" + matriz[1, 0] + "x" + matriz[2, 2] + " = " + s3);

                int suma1 = d1 + d2 + d3;
                int suma2 = s1 + s2 + s3;

                Console.WriteLine("\nSuma diagonal principal: " + d1 + " + " + d2 + " + " + d3 + " = " + suma1);
                Console.WriteLine("Suma diagonal secundaria: " + s1 + " + " + s2 + " + " + s3 + " = " + suma2);

                int det = suma1 - suma2;

                Console.WriteLine("\nDeterminante = " + suma1 + " - " + suma2 + " = " + det);


            }

        }
    }
}
        
    

