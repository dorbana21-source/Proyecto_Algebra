using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOFINALL
{
    public class Multiplicacion /* Creamos otra clase, veamos la clase como "carros"
                                 * y lo que tiene denteo como las marcas, esto nos sirve
                                 * para una mejor organizacion. La hacemos publica. para que
                                 se pueda acceder en ella desde otras clases. */
    {
        public static void Ejecutar()
        {
            Console.WriteLine("FILAS de matriz A:");
            int filasA = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("COLUMNAS de matriz A:");
            int columnasA = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("FILAS de matriz B:");
            int filasB = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("COLUMNAS de matriz B:");
            int columnasB = Convert.ToInt32(Console.ReadLine());

            // Este if valida si se puede hacer la multiplicacion, != signica "No es Igual a"
            if (columnasA != filasB)
            {
                Console.WriteLine("No se pueden multiplicar las matrices.");
                return;
            }

            int[,] A = new int[filasA, columnasA];
            int[,] B = new int[filasB, columnasB];
            int[,] C = new int[filasA, columnasB];

            Console.WriteLine("\nMATRIZ A");
            LeerMatriz(A, filasA, columnasA);

            Console.WriteLine("\nMATRIZ B");
            LeerMatriz(B, filasB, columnasB);

            Console.WriteLine("\nMATRIZ A :");
            MostrarMatriz(A, filasA, columnasA);

            Console.WriteLine("\nMATRIZ B :");
            MostrarMatriz(B, filasB, columnasB);

            Console.WriteLine("\nPROCEDIMIENTO:");

            for (int i = 0; i < filasA; i++)
            {
                for (int j = 0; j < columnasB; j++)
                {
                    int suma = 0;
                    string procedimiento = "";

                    for (int k = 0; k < columnasA; k++)
                    {
                        int multiplicacion = A[i, k] * B[k, j];
                        suma = suma + multiplicacion;

                        procedimiento = procedimiento +
                            "(" + A[i, k] + "x" + B[k, j] + ")";

                        if (k < columnasA - 1)
                        {
                            procedimiento = procedimiento + " + ";
                        }
                    }

                    C[i, j] = suma;

                    Console.WriteLine("C[" + i + "," + j + "] = " + procedimiento + " = " + suma);
                }
            }

            Console.WriteLine("\nRESULTADO FINAL:");
            MostrarMatriz(C, filasA, columnasB);
        }

        static void LeerMatriz(int[,] matriz, int filas, int columnas)
        {
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.WriteLine("Ingrese valor [" + i + "," + j + "]");
                    matriz[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
        }

        static void MostrarMatriz(int[,] matriz, int filas, int columnas)
        {
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
            
        
    


