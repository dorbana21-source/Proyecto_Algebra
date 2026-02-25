using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOFINALL
{
       public class Gauss
        {
            public static void Ejecutar()
            {
                int n = 4;

                double[,] matriz = new double[n, n + 1];

                Console.WriteLine("Ingrese matriz aumentada 4x4:");

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n + 1; j++)
                    {
                        Console.WriteLine("Valor [" + i + "," + j + "]");
                        matriz[i, j] = Convert.ToDouble(Console.ReadLine());
                    }
                }

                Console.WriteLine("\nMatriz inicial:");
                Mostrar(matriz);

               
                for (int k = 0; k < n - 1; k++)
                {
                    for (int i = k + 1; i < n; i++)
                    {
                        double factor = matriz[i, k] / matriz[k, k];

                        Console.WriteLine("\nF" + i + " = F" + i + " - (" + factor + ") * F" + k);

                        for (int j = 0; j < n + 1; j++)
                        {
                            matriz[i, j] = matriz[i, j] - factor * matriz[k, j];
                        }

                        Mostrar(matriz);
                    }
                }

               
                double[] x = new double[n];

                for (int i = n - 1; i >= 0; i--)
                {
                    double suma = matriz[i, n];

                    for (int j = i + 1; j < n; j++)
                    {
                        suma = suma - matriz[i, j] * x[j];
                    }

                    x[i] = suma / matriz[i, i];
                }

                Console.WriteLine("\nResultados:");

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("X" + i + " = " + x[i]);
                }
            }

            static void Mostrar(double[,] m)
            {
                int filas = 4;
                int columnas = 5;

                for (int i = 0; i < filas; i++)
                {
                    for (int j = 0; j < columnas; j++)
                    {
                        Console.Write(m[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }
        }
    }

