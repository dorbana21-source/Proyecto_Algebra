using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOFINALL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            //Esta gran cantidad de Console.WriteLine, son el menu.
            Console.WriteLine("\t\t\t\t\t      ===CALCULADORA DE MATRICES===");
            Console.WriteLine("1. Multiplpicar Matrices.");
            Console.WriteLine("\n===Calculadora de Determinantes===");
            Console.WriteLine("\n2. Regla De Sarrus(3x3)");
            Console.WriteLine("3. Expansion por Laplace");
            Console.WriteLine("\n===Resolver ecuaciones lineales===");
            Console.WriteLine("\n4. Metodo de Cramer");
            Console.WriteLine("5. Metodo de Gauss");

            Console.WriteLine("\nIntroduzca el digito de su opcion");
            int opcion = Convert.ToInt32(Console.ReadLine());
            Console.Clear();

            switch(opcion) //Switch es para opciones, digamos que ponemos 2, asi que switch se ejecutara hasta
                           //que uno de sus casos sea igual a 2, entonces se ejecutara el codigo dentro de ese caso. 
                           //Luego saldra del Switch.
            {
                case 1:
                    Multiplicacion.Ejecutar();
                    break;
                case 2:
                    Determinantes.Ejecutar();
                    break;
                case 3:
                    Laplace.Ejecutar();
                    break;
                case 4:
                    CramerMetodo.Ejecutar();
                    break;
                case 5:
                    Gauss.Ejecutar();
                    break;
                default: //Default, es el caso que se ejecuta si no se ingresa ningun valor que coincida con los casos anteriores.
                    Console.WriteLine("No es una opcion elegible, intente de nuevo");
                    break;

            }
        }
    }
}
