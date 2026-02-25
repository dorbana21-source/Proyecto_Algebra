using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOFINALL
{
    public class CramerMetodo
    {
            public static void Ejecutar()
            {
                Console.WriteLine("Ingrese tamaño del sistema (3 o 4):");
                int n = Convert.ToInt32(Console.ReadLine());

                if (n != 3 && n != 4)
                {
                    Console.WriteLine("Solo se permite 3x3 o 4x4.");
                    return;
                }

                int[,] A = new int[n, n];
                int[] B = new int[n];

                Console.WriteLine("\nIngrese matriz de coeficientes:");

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Console.WriteLine("A[" + i + "," + j + "]");
                        A[i, j] = Convert.ToInt32(Console.ReadLine());
                    }
                }

                Console.WriteLine("\nIngrese vector de resultados:");

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("B[" + i + "]");
                    B[i] = Convert.ToInt32(Console.ReadLine());
                }

                Console.WriteLine("\nMatriz A:");
                MostrarMatriz(A, n);

                int detA = Determinante(A, n);
                Console.WriteLine("\nDeterminante principal (D) = " + detA);

                if (detA == 0)
                {
                    Console.WriteLine("No tiene solución (determinante = 0).");
                    return;
                }

                
                for (int variable = 0; variable < n; variable++)
                {
                    int[,] copia = new int[n, n];

                    
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < n; j++)
                        {
                            copia[i, j] = A[i, j];
                        }
                    }

                   
                    for (int i = 0; i < n; i++)
                    {
                        copia[i, variable] = B[i];
                    }

                    Console.WriteLine("\nMatriz reemplazando columna " + variable + ":");
                    MostrarMatriz(copia, n);

                    int detVariable = Determinante(copia, n);

                    Console.WriteLine("Determinante D" + variable + " = " + detVariable);

                    double resultado = (double)detVariable / detA;

                    Console.WriteLine("X" + variable + " = " + detVariable + " / " + detA + " = " + resultado);
                }
            }

            static int Determinante(int[,] m, int n)
            {
                if (n == 3)
                {
                    int d1 = m[0, 0] * m[1, 1] * m[2, 2];
                    int d2 = m[0, 1] * m[1, 2] * m[2, 0];
                    int d3 = m[0, 2] * m[1, 0] * m[2, 1];

                    int s1 = m[0, 2] * m[1, 1] * m[2, 0];
                    int s2 = m[0, 0] * m[1, 2] * m[2, 1];
                    int s3 = m[0, 1] * m[1, 0] * m[2, 2];

                    int det = (d1 + d2 + d3) - (s1 + s2 + s3);

                    Console.WriteLine("3x3 (Sarrus):");
                    Console.WriteLine("Principal: " + d1 + " + " + d2 + " + " + d3);
                    Console.WriteLine("Secundaria: " + s1 + " + " + s2 + " + " + s3);
                    Console.WriteLine("Det = " + det);

                    return det;
                }
                else 
                {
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

                        int detMenor = Determinante(menor, 3);

                        Console.WriteLine("Elemento: " + m[0, col]);
                        Console.WriteLine("Signo: " + signo);
                        Console.WriteLine("Menor = " + detMenor);

                        det = det + signo * m[0, col] * detMenor;
                    }

                    Console.WriteLine("Det 4x4 = " + det);
                    return det;
                }
            }

            static void MostrarMatriz(int[,] m, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Console.Write(m[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }
        }
    }

