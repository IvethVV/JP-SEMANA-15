using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JP_EJER3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Matriz: 3 sedes x 4 días.
            double[,] ventas = new double[3, 4];
            IngresarVentas(ventas);
            Console.WriteLine("\nMATRIZ DE VENTAS:");
            MostrarMatriz(ventas);
            Console.WriteLine("\nREPORTE DE VENTAS:");
            AnalizarVentas(ventas);
            Console.WriteLine("\nPresione una tecla para finalizar...");
            Console.ReadKey();
        }
        static void IngresarVentas(double[,] ventas)
        {
            for (int i = 0; i < ventas.GetLength(0); i++)
            {
                Console.WriteLine($"\nSede {i + 1} ");
                for (int j = 0; j < ventas.GetLength(1); j++)
                {
                    Console.Write($"Venta del día {j + 1} : S/");
                    // Completa la posición donde se guarda la venta ingresada.
                    ventas[i, j] = double.Parse(Console.ReadLine());
                }
            }
        }
        static void MostrarMatriz(double[,] ventas)
        {
            for (int i = 0; i < ventas.GetLength(0); i++)
            {
                for (int j = 0; j < ventas.GetLength(1); j++)
                {
                    // Completa la posición que se debe mostrar.
                    Console.Write($" {"S/" + ventas[i,j].ToString("F2"),12}");
                }
                Console.WriteLine();
            }
        }
        static void AnalizarVentas(double[,] ventas)
        {
            // Se toma el primer valor como mayor inicial.
            double mayor = ventas[0, 0];
            int filaMayor = 0;
            int colMayor = 0;
            for (int i = 0; i < ventas.GetLength(0); i++)
            {
                // Completa el valor inicial del acumulador de cada sede.
                double totalSede = 0;
                for (int j = 0; j < ventas.GetLength(1); j++)
                {
                    // Completa la suma de ventas de la sede actual.
                    totalSede = totalSede + ventas[i, j];
                    // Completa la comparación para encontrar la mayor venta.
                    if (ventas[i, j] > mayor)
                    {
                        mayor = ventas[i, j];
                        // Guarda la ubicación de la mayor venta.
                        filaMayor = i;
                        colMayor = j;
                    }
                }
                Console.WriteLine($"Sede {i + 1} : S/ {totalSede:F2} ");
            }
            Console.WriteLine($"Mayor venta: S/ {mayor:F2} en sede {filaMayor + 1} , día {colMayor + 1}");
        }
    }
}
