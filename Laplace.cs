using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOFINALL
{
    public class Laplace
    {
        public static void Ejecutar()
        {
            Console.WriteLine("Ingrese tamaño (3 o 4):");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n != 3 && n != 4)
            {
                Console.WriteLine("Solo se permite 3x3 o 4x4.");
                return;
            }

            int[,] matriz = new int[n, n];

            
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.WriteLine("Ingrese valor [" + i + "," + j + "]");
                    matriz[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            
            Console.WriteLine("\nMatriz :\n");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }

            if (n == 3)
            {
                int det = Determinante3x3(matriz);
                Console.WriteLine("\nDeterminante final = " + det);
            }
            else
            {
                int det = Determinante4x4(matriz);
                Console.WriteLine("\nDeterminante final = " + det);
            }
        }

       
        static int Determinante3x3(int[,] m)
        {
            Console.WriteLine("\nExpansión por Laplace (fila 0):\n");

            int a = m[0, 0];
            int b = m[0, 1];
            int c = m[0, 2];

            int det1 = Determinante2x2(m[1, 1], m[1, 2], m[2, 1], m[2, 2]);
            int det2 = Determinante2x2(m[1, 0], m[1, 2], m[2, 0], m[2, 2]);
            int det3 = Determinante2x2(m[1, 0], m[1, 1], m[2, 0], m[2, 1]);

            Console.WriteLine(" " + a + " * (" + det1 + ")");
            Console.WriteLine("- " + b + " * (" + det2 + ")");
            Console.WriteLine("+ " + c + " * (" + det3 + ")");

            int resultado = (a * det1) - (b * det2) + (c * det3);

            Console.WriteLine("\nResultado = " +
                (a * det1) + " - " +
                (b * det2) + " + " +
                (c * det3));

            return resultado;
        }

        
        static int Determinante4x4(int[,] m)
        {
            Console.WriteLine("\nExpansión por Laplace (fila 0):\n");

            int det = 0;

            for (int col = 0; col < 4; col++)
            {
                int[,] menor = new int[3, 3];
                int filaMenor = 0;

                for (int i = 1; i < 4; i++)
                {
                    int colMenor = 0;

                    for (int j = 0; j < 4; j++)
                    {
                        if (j != col)
                        {
                            menor[filaMenor, colMenor] = m[i, j];
                            colMenor++;
                        }
                    }

                    filaMenor++;
                }

                int signo;
                if (col % 2 == 0)
                    signo = 1;
                else
                    signo = -1;

                int detMenor = Determinante3x3(menor);

                Console.WriteLine("\nElemento: " + m[0, col]);
                Console.WriteLine("Signo: " + signo);
                Console.WriteLine("Determinante menor: " + detMenor);
                Console.WriteLine("Multiplicación: " +
                    signo + " * " + m[0, col] + " * " + detMenor);

                det = det + signo * m[0, col] * detMenor;
            }

            return det;
        }

        static int Determinante2x2(int a, int b, int c, int d)
        {
            int principal = a * d;
            int secundaria = b * c;

            Console.WriteLine("   2x2: (" + a + "x" + d + ") - (" + b + "x" + c + ") = " + (principal - secundaria));

            return principal - secundaria;
        }
    }
}
        
    

